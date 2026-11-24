"""Original single-voice practice MIDI encodings of public-domain themes.

No recordings, accompaniment, or MIDI arrangements from other publishers are bundled.
Csardas: eight-bar Allegro theme, ornaments omitted; reference Ricordi plate 102595.
Sakkijarven polkka: traditional A strain, grace notes omitted (JC reference ABC).
"""
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCORES = ROOT / 'Assets/Resources/Scores'

def variable(value):
    result = [value & 127]
    while value >> 7:
        value >>= 7
        result.insert(0, (value & 127) | 128)
    return bytes(result)

def midi(name, notes):
    events = [(0, bytes.fromhex('ff510307a120'))]
    for onset, pitch, duration in notes:
        events.append((round(onset * 480), bytes([144, pitch, 90])))
        events.append((round((onset + duration) * 480), bytes([128, pitch, 0])))
    events.sort(key=lambda e: (e[0], e[1][0]))
    track = bytearray(); previous = 0
    for tick, event in events:
        track += variable(tick - previous) + event; previous = tick
    track += bytes.fromhex('00ff2f00')
    data = b'MThd' + struct.pack('>IHHH', 6, 0, 1, 480)
    data += b'MTrk' + struct.pack('>I', len(track)) + track
    (SCORES / (name + '.bytes')).write_bytes(data)

def sequential(pairs):
    onset = 0; notes = []
    for pitch, duration in pairs:
        notes.append((onset, pitch, duration)); onset += duration
    return notes

# Familiar refrain, first half; relative rhythm retained, air tempo applied by BloomChart.
jingle = [(64,1),(64,1),(64,2),(64,1),(64,1),(64,2),
          (64,1),(67,1),(60,1.5),(62,.5),(64,4),
          (65,1),(65,1),(65,1.5),(65,.5),(65,1),(64,1),(64,1),(64,.5),(64,.5),
          (62,1),(62,1),(64,1),(62,2),(67,2)]
# Keep the recognizable refrain hook, then a short D-C closing cadence.
jingle=jingle[:11];jingle[-1]=(64,2);jingle += [(62,1),(60,2)]
midi('jingle-bells', sequential(jingle))

# A minor traditional Finnish strain, 2/4, sixteenth-note unit in reference ABC.
finnish = [
    (81,.5),(76,.5),(74,.5),(72,.5),
    (72,.5),(71,.5),(71,.5),(72,.25),(74,.25),
    (76,.75),(74,.25),(72,.5),(71,.5),
    (71,.5),(69,.5),(69,.5),(72,.25),(76,.25),
    (81,.5),(76,.5),(74,.5),(72,.5),
    (72,.5),(71,.5),(71,.5),(72,.25),(74,.25),
    (76,.5),(74,.5),(72,.5),(71,.5),(69,1)]
midi('sakkijarven-polkka', sequential(finnish))

# Ukko Nooa / Gubben Noak: traditional tune, C-major single-voice encoding.
# Finnish teaching reference: https://piano.markussilvo.fi/en/pieces/ukko-nooa/
noah_phrase = [(60,1),(60,1),(60,1),(64,1),(62,1),(62,1),(62,1),(65,1),
               (64,1),(64,1),(62,1),(62,1),(60,4)]
noah_middle = [(64,1)]*4 + [(67,2),(65,2)] + [(62,1)]*4 + [(65,2),(64,2)]
midi('ukko-nooa', sequential(noah_phrase + noah_middle + noah_phrase))

# D minor Allegro vivace theme; onset gaps include notated rests and ties.
fast = [(0,74,.5),(.5,86,.5),(1.5,82,.5),(2.5,81,.5),(3.5,77,.5),
        (4,76,.5),(4.5,74,1),(5.5,73,.5),(6,74,1.5)]
for bar, pitches in [(8,[74,76,77,76,74,76,77,76])]:
    fast += [(bar+i*.25,pitch,.25) for i,pitch in enumerate(pitches)]
fast += [(10,74,1.5)]
midi('czardas', fast)

path = SCORES / 'catalog.json'
manifest = json.loads(path.read_text(encoding='utf-8-sig'))
for entry in manifest['songs']:
    if entry['id'] == 'happy-birthday': entry.update(level=1,start=12,limit=13,title='Happy Birthday - final phrases')
new = [
    dict(file='jingle-bells', title='Jingle Bells - chorus highlight', composer='J. L. Pierpont', category='Traditional', id='jingle-bells', level=2, limit=13, track=0, source='Public-domain refrain hook with a short practice cadence / original MIDI'),
    dict(file='sakkijarven-polkka', title='Sakkijarven polkka - Finland', composer='Traditional Finnish', category='Traditional', id='sakkijarven-polkka', level=4, limit=64, track=0, source='https://trillian.mit.edu/~jc/music/abc/Finland/tune/Sakkijarven_polkka_Am.abc'),
    dict(file='czardas', title='Csardas - fast highlight', composer='Vittorio Monti', category='Violin', id='czardas', level=5, limit=18, track=0, source='Ricordi ca.1904: Allegro motif and flourish with short tonic practice cadence / original MIDI; ornaments omitted'),
    dict(file='ukko-nooa', title='Ukko Nooa - theme highlight', composer='C. M. Bellman / Traditional', category='Traditional', id='ukko-nooa', level=4, start=13, limit=25, track=0, source='Public-domain upper phrase and closing theme / original MIDI; https://piano.markussilvo.fi/en/pieces/ukko-nooa/')]
for entry in new:
    manifest['songs'] = [e for e in manifest['songs'] if e['id'] != entry['id']]
    manifest['songs'].append(entry)
manifest['songs']=[e for e in manifest['songs'] if e['id'] in ['happy-birthday','jingle-bells','ukko-nooa','czardas']]
path.write_text(json.dumps(manifest, indent=2)+'\n', encoding='utf-8')
print('Wrote four single-voice scores; built-in catalog:',len(manifest['songs'])+5)
