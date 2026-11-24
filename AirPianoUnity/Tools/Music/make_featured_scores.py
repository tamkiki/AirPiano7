"""Prepare the fixed five-song catalog from local, attributed MIDI sources."""
from pathlib import Path
import json,struct,shutil
ROOT=Path(__file__).resolve().parents[2]
SCORES=ROOT/'Assets/Music/Resources/Scores'
def vl(d,i):
 value=0
 while True:
  b=d[i];i+=1;value=(value<<7)|(b&127)
  if b<128:return value,i
def pitches(path,track,start,limit):
 d=path.read_bytes();i=8+int.from_bytes(d[4:8],'big');index=0
 while i<len(d):
  size=int.from_bytes(d[i+4:i+8],'big');end=i+8+size;i+=8;tick=0;running=0;notes={}
  while i<end:
   delta,i=vl(d,i);tick+=delta;status=d[i]
   if status&128:i+=1;running=status if status<240 else running
   else:status=running
   if status==255:
    i+=1;size,i=vl(d,i);i+=size
   elif status in (240,247):size,i=vl(d,i);i+=size
   else:
    count=1 if status&240 in (192,208) else 2;event=d[i:i+count];i+=count
    if status&240==144 and event[1]>0:notes[tick]=max(notes.get(tick,0),event[0])
  if index==track:return [p-60 for _,p in sorted(notes.items())][start:start+limit]
  index+=1;i=end
 raise ValueError('Missing melody track')
def var(n):
 v=[n&127]
 while n>>7:n>>=7;v.insert(0,(n&127)|128)
 return bytes(v)
# Complete familiar Ode theme, written as a single upper melody with two cadences.
ode=[2,2,3,4,4,3,2,1,0,0,1,2,2,1,1,2,2,3,4,4,3,2,1,0,0,1,2,1,0,0]
intervals=[0,2,4,5,7,9,11];events=[];tick=0
for i,n in enumerate(ode):
 duration=960 if i in (14,29) else 480;note=60+intervals[n]
 events.extend([(tick,bytes([144,note,90])),(tick+duration,bytes([128,note,0]))]);tick+=duration
body=bytearray(bytes.fromhex('00ff510307a120'));last=0
for at,event in sorted(events,key=lambda e:(e[0],e[1][0])):body+=var(at-last)+event;last=at
body+=bytes.fromhex('00ff2f00')
(SCORES/'ode-to-joy.bytes').write_bytes(b'MThd'+struct.pack('>IHHH',6,0,1,480)+b'MTrk'+struct.pack('>I',len(body))+body)
for name in ('canon','fur-elise'):shutil.copyfile(ROOT/'Reference/Scores'/(name+'.mid'),SCORES/(name+'.bytes'))
entries=[
 dict(file='happy-birthday',title='Happy Birthday - final phrases',composer='Traditional',category='Traditional',id='happy-birthday',level=1,start=12,limit=13,track=0,source='Public-domain melody / original practice MIDI'),
 dict(file='ukko-nooa',title='Ukko Nooa - theme highlight',composer='C. M. Bellman / Traditional',category='Traditional',id='ukko-nooa',level=2,start=13,limit=25,track=0,source='Public-domain upper phrase and closing theme / original practice MIDI'),
 dict(file='ode-to-joy',title='Ode to Joy - theme',composer='L. van Beethoven',category='Classical',id='ode-to-joy',level=3,start=0,limit=30,track=0,source='Public-domain theme / original single-voice practice MIDI'),
 dict(file='canon',title='Canon in D - flowing variation',composer='J. Pachelbel',category='Classical',id='canon',level=4,start=25,limit=33,track=1,source='Mutopia / CanonInD / Jim Paterson, typeset by Jonty Davis / CC BY 3.0; melody beats 48-64'),
 dict(file='fur-elise',title='Fur Elise - opening theme',composer='L. van Beethoven',category='Classical',id='fur-elise',level=5,start=0,limit=35,track=1,source='Mutopia / fur_Elise_WoO59 / Stelios Samelis / Public Domain; opening A-theme through tonic cadence')]
(SCORES/'catalog.json').write_text(json.dumps(dict(songs=entries),indent=2)+'\n')
expected=[dict(id=e['id'],pitches=pitches(SCORES/(e['file']+'.bytes'),e['track'],e['start'],e['limit'])) for e in entries]
assert [len(x['pitches']) for x in expected]==[13,25,30,33,35]
assert expected[3]['pitches'][0]==14 and expected[3]['pitches'][-1]==2
assert expected[4]['pitches'][:9]==[16,15,16,15,16,11,14,12,9] and expected[4]['pitches'][-1]==9
(SCORES/'expected.json').write_text(json.dumps(dict(songs=expected),indent=2)+'\n')
print('CORE_FIVE_READY',[(e['id'],e['pitches'][:5],e['pitches'][-1]) for e in expected])
