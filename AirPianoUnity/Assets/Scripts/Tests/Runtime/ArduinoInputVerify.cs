using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;
namespace DesertBloom {
 public static class ArduinoInputVerify {
  sealed class FakePort:IArduinoTransport {
   public readonly ConcurrentQueue<object> Input=new ConcurrentQueue<object>();
   public bool FailOpen;public int OpenDelay;public volatile bool Disposed;string remainder="";
   public void Open(){if(OpenDelay>0)Thread.Sleep(OpenDelay);if(FailOpen)throw new IOException("simulated unplugged board");}
   public void Emit(string value)=>Input.Enqueue(value);
   public int Read(char[] buffer,int offset,int count){
    if(remainder.Length==0){if(!Input.TryDequeue(out object item)){Thread.Sleep(5);throw new TimeoutException();}if(item is Exception error)throw error;remainder=(string)item;}
    int size=Math.Min(count,remainder.Length);remainder.CopyTo(0,buffer,offset,size);remainder=remainder.Substring(size);return size;
   }
   public void Dispose(){Disposed=true;}
  }
  static void Check(bool ok,string text){if(!ok)throw new Exception("ARDUINO_INPUT_FAIL "+text);UnityEngine.Debug.Log("ARDUINO_INPUT_CHECK "+text);}
  static IEnumerator Await(Func<bool> condition,string stage,double seconds=3){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!condition() && Time.realtimeSinceStartupAsDouble<end)yield return null;Check(condition(),stage);}
  public static void Rules(){
   var parser=new ArduinoStreamParser();var frames=new List<ArduinoPacket>();parser.Feed("IN",frames.Add);parser.Feed("FO,AIRPIANO_MEGA2560,1\r\nNO",frames.Add);parser.Feed("TE,0,25\nSTATE,0,25\nSTATE,-1,10\nNOTE,-1,-1\n",frames.Add);
   Check(frames.Count==5 && frames[0].Kind==ArduinoPacketKind.Info && frames[1].Kind==ArduinoPacketKind.Note && frames[2].Kind==ArduinoPacketKind.State && frames[3].Zone==-1,"fragmented INFO/NOTE/STATE, CRLF, release and out-of-zone distance");
   frames.Clear();parser.Feed("NOTE,7,25\nNOTE,0,NaN\nNOTE,0,Infinity\nNOTE,0,-1\nNOTE,-1,30\nSTATE,0,-1\nSTATE,-1,-2\nNOTE,0,221\n"+new string('x',500)+"\nNOTE,6,160\n",frames.Add);
   Check(frames.Count==1 && frames[0].Zone==6,"invalid and oversized packets rejected, next valid packet recovers");
  }
  public static IEnumerator Run(BloomApp app,string folder){
   Rules();var serial=app.Serial;serial.Disconnect();serial.Port="COM3";serial.BaudRate=9600;serial.ReconnectDelayMilliseconds=150;serial.MaxNoteAgeSeconds=.5f;serial.HeartbeatTimeoutSeconds=4;
   var plans=new ConcurrentQueue<FakePort>();var created=new ConcurrentBag<FakePort>();var settings=new ConcurrentQueue<string>();
   var first=new FakePort{FailOpen=true};var live=new FakePort();var recovered=new FakePort();plans.Enqueue(first);plans.Enqueue(live);plans.Enqueue(recovered);
   serial.TransportFactory=(port,baud)=>{settings.Enqueue(port+"/"+baud);if(!plans.TryDequeue(out var fake))fake=new FakePort();created.Add(fake);return fake;};
   try {
    app.NewTake();app.SetGuide(false);app.UseOriginalSound();app.SetTheme(BloomTheme.Dino);serial.Connect();
    yield return Await(()=>serial.State==ArduinoLinkState.Retrying,"missing device reports retrying rather than connected");Check(serial.Running && !serial.IsConnected && !serial.InputReady && serial.CurrentZone==-1,"connection request is distinct from ready sensor");
    yield return Await(()=>serial.IsConnected,"automatic retry opens simulated Mega2560");Check(!serial.InputReady,"open USB waits for a valid sensor frame");
    live.Emit("INFO,AIRPIANO_MEGA2560,1\nNOTE,-1,-1\n");yield return Await(()=>serial.InputReady,"firmware boot and release handshake ready");
    for(int key=0;key<7;key++){
     int before=app.RecordedCount;double cm=25+21*key;live.Emit("NOTE,-1,-1\nNO");live.Emit("TE,"+key+","+cm+"\r\nNOTE,"+key+","+cm+"\nSTATE,"+key+","+cm+"\n");
     yield return Await(()=>app.RecordedCount==before+1,"worker-to-Unity key "+key);yield return new WaitForSeconds(.03f);
     Check(app.RecordedCount==before+1 && app.RecordedNotes[before].Note==key && serial.CurrentZone==key,"held NOTE and STATE do not retrigger key "+key);
    }
    int count=app.RecordedCount;live.Emit("STATE,6,151\nSTATE,6,151\ninvalid\nNOTE,9,25\n");yield return new WaitForSeconds(.08f);Check(app.RecordedCount==count,"telemetry and invalid input never play notes");
    app.UI.BrowseSongsButton.onClick.Invoke();live.Emit("NOTE,-1,-1\nNOTE,0,25\n");yield return new WaitForSeconds(.08f);Check(app.UI.LibraryVisible && app.RecordedCount==count,"song modal blocks physical sensor notes");app.UI.DismissMenus();
    app.UI.InstrumentButton.onClick.Invoke();live.Emit("NOTE,-1,-1\nNOTE,1,46\n");yield return new WaitForSeconds(.08f);Check(app.UI.SoundMenuVisible && app.RecordedCount==count,"sound modal blocks physical sensor notes");app.UI.DismissMenus();
    app.UI.PortInput.ActivateInputField();yield return null;yield return null;live.Emit("NOTE,-1,-1\nNOTE,2,67\n");yield return new WaitForSeconds(.08f);Check(app.UI.EditingPort && app.RecordedCount==count,"COM text editing blocks physical sensor notes");app.UI.PortInput.DeactivateInputField();UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);yield return null;yield return null;
    serial.HeartbeatTimeoutSeconds=.2f;live.Emit("STATE,6,151\n");yield return new WaitForSeconds(.08f);yield return new WaitForSeconds(.25f);Check(!serial.InputReady && serial.CurrentZone==-1 && app.RecordedCount==count,"missing heartbeat releases stale sensor without phantom note");
    serial.HeartbeatTimeoutSeconds=4;live.Emit("STATE,6,151\n");yield return Await(()=>serial.InputReady,"heartbeat recovers sensor readiness");Check(app.RecordedCount==count,"heartbeat recovery does not replay held key");
    live.Emit("NOTE,-1,-1\nNOTE,0,25\n");Thread.Sleep(650);yield return null;yield return null;Check(app.RecordedCount==count,"old queued notes are dropped after main-thread stall");
    live.Emit("NOTE,-1,-1\nNOTE,0,25\n");yield return Await(()=>app.RecordedCount==count+1,"fresh input after stall works");
    app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(2);app.Challenge.StartRun();int target=app.Challenge.Engine.Expected;
    live.Emit("NOTE,-1,-1\nNOTE,"+target+",25\nSTATE,"+target+",25\n");yield return Await(()=>serial.CurrentZone==target,"hand settles in first zone during countdown");
    while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.1)yield return null;
    Check(app.Challenge.Engine.Hits==1 && app.RecordedCount==1,"held first zone plays once at Go without artificial release");
    int travelSounds=app.Audio.MelodyPlayed,travelRecords=app.RecordedCount;int crossing=(app.Challenge.Engine.Expected+1)%7;
    live.Emit("NOTE,-1,-1\nNOTE,"+crossing+",25\n");yield return Await(()=>serial.CurrentZone==crossing,"intermediate Arduino zone received before target beat");yield return new WaitForSeconds(.06f);
    Check(app.Audio.MelodyPlayed==travelSounds && app.RecordedCount==travelRecords && app.Challenge.Engine.Wrong==0,"early Arduino travel zones add no stray melody notes, recording or penalty");
    double due=app.Challenge.Engine.Due;target=app.Challenge.Engine.Expected;while(AudioSettings.dspTime<due+.25)yield return null;
    live.Emit("NOTE,-1,-1\nNOTE,"+target+",25\n");yield return Await(()=>app.Challenge.Engine.Hits==2,"Arduino compensated second gesture accepted");Check(app.Challenge.Engine.Perfect==2 && app.Challenge.Engine.Wrong==0,"250ms Arduino compensation follows original timing strategy");
    app.NewTake();app.SetGuide(false);live.Emit("NOTE,6,151\n");live.Input.Enqueue(new IOException("simulated unplug"));Thread.Sleep(30);
    yield return Await(()=>serial.State==ArduinoLinkState.Retrying,"unplug reports retry and releases zone");Check(serial.CurrentZone==-1 && !serial.InputReady && app.RecordedCount==0,"unplug clears buffered old notes");
    yield return Await(()=>serial.IsConnected,"USB reconnect reopens without duplicate reader");recovered.Emit("INFO,AIRPIANO_MEGA2560,1\nNOTE,0,25\n");yield return Await(()=>app.RecordedCount==1,"same key plays again after reconnect");
    var flood=new System.Text.StringBuilder();for(int i=0;i<2000;i++)flood.Append("NOTE,").Append(i%7).Append(",25\n");int beforeFlood=app.RecordedCount;recovered.Emit(flood.ToString());Thread.Sleep(80);yield return null;yield return null;
    Check(app.RecordedCount-beforeFlood<=8 && serial.IsConnected,"overflow is bounded and suppresses a delayed note burst");
    int afterFlood=app.RecordedCount;recovered.Emit("NOTE,-1,-1\nNOTE,2,67\n");yield return Await(()=>app.RecordedCount==afterFlood+1,"release and re-entry recover after overflow");
    serial.Disconnect();yield return Await(()=>ArduinoInput.LiveWorkerCount==0,"disconnect releases transport worker");
    var slow=new FakePort{OpenDelay=500};serial.TransportFactory=(p,b)=>{created.Add(slow);return slow;};serial.Connect();yield return new WaitForSeconds(.03f);
    var timer=Stopwatch.StartNew();serial.Disconnect();serial.TransportFactory=(p,b)=>{var f=new FakePort();created.Add(f);return f;};serial.Connect();timer.Stop();Check(timer.ElapsedMilliseconds<100,"connect/disconnect does not block UI during a slow port open");
    yield return Await(()=>serial.IsConnected,"new connection waits for previous open to close");Check(ArduinoInput.LiveWorkerCount==1 && slow.Disposed,"only one reader owns the port after rapid reconnect");
    for(int i=0;i<20;i++){serial.Connect();serial.Disconnect();}yield return Await(()=>ArduinoInput.LiveWorkerCount==0,"20 rapid reconnects leave no worker leak");
    serial.Connect();yield return Await(()=>serial.IsConnected,"transport opens before component-disable test");serial.enabled=false;yield return Await(()=>ArduinoInput.LiveWorkerCount==0,"disabling component releases port");serial.enabled=true;
    Check(created.All(p=>p.Disposed) && settings.All(s=>s=="COM3/9600"),"all opened transports disposed and COM3/9600 configuration used");
    app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(1);UnityEngine.Debug.Log("ARDUINO_INPUT_PASS parser / 7 zones / no repeated holds / diagnostics / stale and overflow / scoring compensation / retry-unplug-reconnect / nonblocking teardown / no leaks; SIMULATED transport, not physical USB");
   }finally{serial.Disconnect();serial.enabled=true;serial.TransportFactory=null;serial.Port="COM3";serial.BaudRate=9600;serial.ReconnectDelayMilliseconds=1500;serial.HeartbeatTimeoutSeconds=4;}
  }
 }
}
