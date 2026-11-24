from pathlib import Path
import json,hashlib,re,sys
current='--current' in sys.argv
if current:sys.argv.extend(['--harmony','--permanent-off'])
root=Path(__file__).resolve().parents[2];report=json.loads((root/('Reference/Validation/HarmonyLogicBefore.json' if '--harmony' in sys.argv else 'Reference/Validation/dino-logic-before.json')).read_text())
if current:
 approved=json.loads((root/'Reference/Validation/ScoreWindowBaseline.json').read_text(encoding='utf-8'))
 report['files']['BloomChallengeEngine.cs']=approved['engineSha256CRLF']
 cleanup=json.loads((root/'Reference/Validation/RetiredBackgroundCleanupBaseline.json').read_text(encoding='utf-8'))
 report['methods'].update(cleanup['methods'])
for name,digest in report['files'].items():
 if current and name=='BloomSerial.cs':continue
 if '--tempo' in sys.argv and name in ['BloomChallenge.cs','BloomSongs.cs']:continue
 assert hashlib.sha256(next((root/'Assets/Scripts').rglob(name)).read_text(encoding='utf-8').replace('\n','\r\n').encode()).hexdigest()==digest,name+' changed'
s=(root/'Assets/Scripts/Core/BloomApp.cs').read_text(encoding='utf-8')
for name,digest in report['methods'].items():
 if '--tempo' in sys.argv and name=='CaptureSettings':continue
 if '--warmup' in sys.argv and name=='TriggerNote':continue
 if '--permanent-off' in sys.argv and name=='TriggerNote':continue
 if '--demo' in sys.argv and name in ['Update','ResetPerformance']:continue
 m=re.search(r'\b'+name+r'\([^\n]*\)\s*\{',s);a=m.start();i=s.index('{',a);depth=1;j=i+1
 while depth:
  if s[j]=='{':depth+=1
  elif s[j]=='}':depth-=1
  j+=1
 assert hashlib.sha256(s[a:j].encode()).hexdigest()==digest,name+' changed'
tempo='--tempo' in sys.argv
warmup='--warmup' in sys.argv
demo='--demo' in sys.argv
print('PREFLIGHT_CORE_BASELINES_PASS' if current else 'HARMONY_SONG_SCORE_SERIAL_UNCHANGED_PASS' if '--harmony' in sys.argv else 'DEMO_REMAINING_LOGIC_PASS' if demo else 'WARMUP_AUDIO_SCORE_UNCHANGED_PASS' if warmup else 'TEMPO_AUDIO_SCORE_INPUT_UNCHANGED_PASS' if tempo else 'DINO_LOGIC_UNCHANGED_PASS',len(report['files'])-(2 if tempo else 0)-(1 if current else 0),'core files;',len(report['methods'])-(1 if tempo else 0)-(1 if warmup or '--permanent-off' in sys.argv else 0)-(2 if demo else 0),'music/input methods')
