using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DesertBloom {
    public sealed partial class BloomUI {
        RectTransform settingsScrim,settingsPanel,historyScrim,gameContext,freeContext;
        Button freeModeButton,gameModeButton,settingsButton,historyButton;
        TMP_Text historyRows,historySummary,historyPageLabel;
        int historyPage;bool historyAll;
        public bool GameModeSelected {get;private set;}
        public bool LevelSelected {get;private set;}
        public bool ModernModalVisible=>(settingsScrim!=null && settingsScrim.gameObject.activeSelf) || (historyScrim!=null && historyScrim.gameObject.activeSelf) || RulesVisible;
        public Button FreeModeButton=>freeModeButton;
        public Button GameModeButton=>gameModeButton;
        public Button SettingsButton=>settingsButton;
        public Button HistoryButton=>historyButton;
        public bool SettingsVisible=>settingsScrim!=null && settingsScrim.gameObject.activeSelf;
        public bool HistoryVisible=>historyScrim!=null && historyScrim.gameObject.activeSelf;
        public string HistoryText=>historyRows==null?"":historyRows.text;
        public string ProgressText=>historySummary==null?"":historySummary.text;
        static void Place(Component control,float x,float y,float w,float h){
            var r=(RectTransform)control.transform;r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);
            if(control is Button){var label=r.Find("Label") as RectTransform;if(label!=null){label.anchorMin=Vector2.zero;label.anchorMax=Vector2.one;label.offsetMin=new Vector2(3,0);label.offsetMax=new Vector2(-3,0);}}
        }
        void InitializeModernUI(RectTransform top,RectTransform serial,RectTransform take,RectTransform themes){
            Place(top,12,16,1256,64);
            Label(top,"App title",18,12,142,38,"AirPiano",24,TextAlignmentOptions.MidlineLeft);
            freeModeButton=Action(top,"Free Mode",174,14,136,()=>SelectMode(false),36);
            gameModeButton=Action(top,"Game Mode",318,14,142,()=>SelectMode(true),36);
            Place(guide,482,14,108,36);Place(demo,602,14,188,36);
            Place(reset,802,14,110,36);
            settingsButton=Action(top,"Settings",924,14,142,ShowSettings,36);
            historyButton=Action(top,"My progress",1078,14,160,ShowHistory,36);
            foreach(var button in top.GetComponentsInChildren<Button>()){var text=button.GetComponentInChildren<TMP_Text>();if(text!=null)text.fontSize=14;}
            demo.onClick.RemoveAllListeners();demo.onClick.AddListener(ListenToSong);
            settingsScrim=Panel(transform,"Settings overlay",0,0,1280,720);settingsScrim.GetComponent<Image>().color=new Color(.025f,.04f,.07f,.88f);settingsScrim.GetComponent<Image>().raycastTarget=true;
            settingsPanel=Panel(settingsScrim,"Settings dialog",330,140,620,430);settingsPanel.GetComponent<Image>().color=new Color(.09f,.11f,.16f,1);
            Label(settingsPanel,"Settings heading",22,12,420,32,"Settings",23,TextAlignmentOptions.MidlineLeft);
            Action(settingsPanel,"Done",516,14,82,()=>settingsScrim.gameObject.SetActive(false),30);
            var done=settingsPanel.Find("Done").GetComponent<Button>();done.onClick.RemoveAllListeners();done.onClick.AddListener(()=>{settingsScrim.gameObject.SetActive(false);ReleaseTextFocus();});
            instrument.transform.SetParent(settingsPanel,false);Place(instrument,22,60,576,36);
            serial.SetParent(settingsPanel,false);Place(serial,22,112,270,178);
            portList.SetParent(settingsPanel,false);Place(portList,34,186,198,40);
            themes.SetParent(settingsPanel,false);Place(themes,314,112,284,120);
            offset.transform.SetParent(settingsPanel,false);Place(offset,314,250,284,30);
            Label(settingsPanel,"Timing help",314,288,280,54,"Offset adjusts Arduino scoring only.\nIt does not delay sound.",11,TextAlignmentOptions.TopLeft).enableWordWrapping=true;
            Label(settingsPanel,"Connection help",22,360,576,40,"Close serial monitors before connecting. Press Esc to return to playing.",12,TextAlignmentOptions.MidlineLeft).enableWordWrapping=true;
            settingsScrim.gameObject.SetActive(false);
            freeContext=take;Place(take,12,112,210,210);
            Label(take,"Free play help",12,132,186,68,"Press a numbered key to play.\nRelease and press again to repeat.\nYour notes are recorded automatically.",11,TextAlignmentOptions.TopLeft).enableWordWrapping=true;
            gameContext=(RectTransform)browseSongs.transform.parent;Place(gameContext,12,112,210,398);
            Place(browseSongs,12,34,186,34);Place(librarySelection,12,82,186,60);Place(libraryCategory,12,150,186,24);Place(songInfo,12,184,186,72);Place(gameSpeed,12,260,186,30);Place(startRun,12,304,186,38);
            var shortcut=gameContext.Find("Start shortcut");if(shortcut!=null)shortcut.GetComponent<TMP_Text>().text="ENTER selects / starts / ends";
            if(shortcut!=null)Place(shortcut.GetComponent<RectTransform>(),12,354,186,20);
            Place(readout,256,88,768,26);
            var keyboard=(RectTransform)PianoKeys[0].transform.parent;Place(keyboard,248,568,784,130);
            for(int i=0;i<7;i++){
                Place(PianoKeys[i],11+i*(768f/7),6,102,116);Place(keys[i],0,0,102,116);
                Place(noteLabels[i],0,22,102,48);Place(keyShortcuts[i],0,80,102,28);
                var glow=keys[i].transform.Find("Press glow");if(glow!=null)Place(glow.GetComponent<RectTransform>(),1,1,100,114);
            }
            StyleKeyboard(keyboard);
            Place(guidePanel,256,518,768,40);Place(guideProgress,16,0,736,19);Place(guideSequence,16,19,736,19);
            Place(runHud,256,510,768,48);Place(runFeedback,16,25,736,19);Place(runNext,16,25,736,19);
            var track=runHud.Find("Progress track");if(track!=null)Place(track.GetComponent<RectTransform>(),16,45,736,3);Place(runProgress,16,45,0,3);
            InitializeHistoryUI();InitializeRulesUI();InitializePauseUI();
            app.SetGuide(false);GameModeSelected=LevelSelected=false;
        }
        public void NotifySongSelected(bool freeSelection=false){if(!freeSelection)LevelSelected=GameModeSelected=true;}
        public void EnterGameModeForRun(){LevelSelected=GameModeSelected=true;}
        public void PrimaryAction(){
            if(app.Replay){app.StopPlayback();return;}
            if(app.Challenge.Active){app.Challenge.EndRun();return;}
            if(!GameModeSelected || !LevelSelected){SelectMode(true);return;}
            app.Challenge.StartRun();
        }
        public void OpenLevelSelection(){
            if(!GameModeSelected)app.PreserveFreeTakeForRun();
            app.Challenge.Cancel();app.StopPlayback();GameModeSelected=true;songLibraryForFree=false;
            portList.gameObject.SetActive(false);CloseModernMenus();
            if(instrumentMenu!=null)instrumentMenu.gameObject.SetActive(false);
            SetLibraryContext();RefreshSongLibrary();libraryScrim.gameObject.SetActive(true);libraryScrim.SetAsLastSibling();
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(null);
        }
        void SelectMode(bool game){
            if(game && !GameModeSelected)app.PreserveFreeTakeForRun();
            if(app.Challenge.Active)app.Challenge.EndRun();
            app.Challenge.Cancel();app.StopPlayback();DismissMenus();GameModeSelected=game;
            if(game){OpenLevelSelection();return;}
            app.RestoreFreeTakeAfterRun();
            app.SetGuide(false);
        }
        public void ListenToSong(){
            if(app.Challenge.Active || app.TakeReplay)return;
            if(app.Demo){app.StopPlayback();return;}
            app.StartDemo();
        }
        void ShowSettings(){
            app.StopPlayback();DismissMenus();settingsScrim.gameObject.SetActive(true);settingsScrim.SetAsLastSibling();
        }
        public void CloseModernMenus(){if(settingsScrim!=null)settingsScrim.gameObject.SetActive(false);if(historyScrim!=null)historyScrim.gameObject.SetActive(false);if(rulesScrim!=null)rulesScrim.gameObject.SetActive(false);}
        public void ReleaseTextFocus(){
            if(port!=null)port.DeactivateInputField();
            textInputReleaseFrame=Time.frameCount+1;
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(null);
            foreach(var key in keyPress)if(key!=null)key.ResetInteraction();
        }
        void RefreshModernUI(){
            if(freeContext==null)return;
            RefreshPauseUI();
            if(freeSongTitle.text!=app.SelectedSong.Title)freeSongTitle.text=app.SelectedSong.Title;
            freeSongButton.interactable=!app.Replay && !app.Challenge.Active;
            if(app.Challenge.Active || app.Challenge.ResultsVisible)GameModeSelected=true;
            freeContext.gameObject.SetActive(!GameModeSelected);gameContext.gameObject.SetActive(GameModeSelected);
            State(freeModeButton,"Free Mode",!GameModeSelected);State(gameModeButton,"Game Mode",GameModeSelected);
            guide.gameObject.SetActive(!GameModeSelected);
            Place(demo,GameModeSelected?482:602,14,GameModeSelected?308:188,36);
            foreach(var key in PianoKeys)key.interactable=!app.Replay;
            settingsButton.interactable=historyButton.interactable=!app.Challenge.Active && !app.Replay;
            gameModeButton.interactable=!app.Challenge.Active;
            freeRules.interactable=gameRules.interactable=!app.Challenge.Active && !app.Replay;
            if(historyScrim.gameObject.activeSelf)RefreshHistory();
        }
        void InitializeHistoryUI(){
            historyScrim=Panel(transform,"Progress history overlay",0,0,1280,720);historyScrim.GetComponent<Image>().color=new Color(.025f,.04f,.07f,.9f);historyScrim.GetComponent<Image>().raycastTarget=true;
            var panel=Panel(historyScrim,"Progress history dialog",270,102,740,518);panel.GetComponent<Image>().color=new Color(.09f,.11f,.16f,1);
            Label(panel,"Progress title",22,12,500,34,"My progress",24,TextAlignmentOptions.MidlineLeft);
            Action(panel,"Close",626,14,92,()=>historyScrim.gameObject.SetActive(false),30);
            Action(panel,"Current level",22,62,168,()=>{historyAll=false;historyPage=0;},30);
            Action(panel,"All levels",202,62,148,()=>{historyAll=true;historyPage=0;},30);
            historySummary=Label(panel,"Progress comparison",22,106,696,54,"",13,TextAlignmentOptions.TopLeft);historySummary.enableWordWrapping=true;
            historyRows=Label(panel,"Attempt rows",22,178,696,272,"",13,TextAlignmentOptions.TopLeft);historyRows.enableWordWrapping=false;
            Action(panel,"Previous",22,466,116,()=>{historyPage=Mathf.Max(0,historyPage-1);},30);
            historyPageLabel=Label(panel,"History page",258,466,224,30,"",12);
            Action(panel,"Next",602,466,116,()=>{historyPage++;},30);
            historyScrim.gameObject.SetActive(false);
        }
        public void ShowHistory(){
            DismissMenus();historyPage=0;historyAll=false;RefreshHistory();historyScrim.gameObject.SetActive(true);historyScrim.SetAsLastSibling();
        }
        void RefreshHistory(){
            var attempts=new List<BloomAttempt>();var same=new List<BloomAttempt>();var song=app.SelectedSong;float speed=app.Challenge.Speed;
            for(int i=app.Challenge.History.Attempts.Count-1;i>=0;i--){var a=app.Challenge.History.Attempts[i];bool comparable=a.SongId==song.Id && a.ChartVersion==song.ScoreVersion && Mathf.Abs(a.Speed-speed)<.001f;if(historyAll || comparable)attempts.Add(a);if(comparable && a.Completed)same.Add(a);}
            int pages=Mathf.Max(1,(attempts.Count+5)/6);historyPage=Mathf.Clamp(historyPage,0,pages-1);
            int best=0;foreach(var a in same)best=Mathf.Max(best,a.Score);
            string comparison=same.Count>=2?"Change from previous: "+(same[0].Score-same[1].Score).ToString("+0;-0;0",CultureInfo.InvariantCulture)+" points":"Complete two attempts at this level and speed to compare results.";
            historySummary.text="Level "+song.Level+" / "+speed.ToString("0.00")+"x   |   Completed: "+same.Count+"   |   Best: "+best+" / 100\n"+comparison;
            var rows=new System.Text.StringBuilder();
            if(attempts.Count==0)rows.Append("No attempts yet.\nSelect a level and play a run to start your history.");
            for(int i=historyPage*6;i<Mathf.Min(attempts.Count,historyPage*6+6);i++){
                var a=attempts[i];DateTime when;string date=DateTime.TryParse(a.Utc,CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out when)?when.ToLocalTime().ToString("dd MMM HH:mm",CultureInfo.InvariantCulture):"Saved attempt";
                rows.Append(date+"   Level "+a.Level+" / "+a.Speed.ToString("0.00")+"x   "+a.Score+" / 100   "+a.Accuracy.ToString("F0")+"%   "+(a.Completed?"Completed":"Ended early")+"\n\n");
            }
            historyRows.text=rows.ToString();historyPageLabel.text=(historyPage+1)+" / "+pages+"   |   "+attempts.Count+" attempts";
        }
    }
}
