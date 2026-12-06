# WaldoVeins: writes lang/<code>.txt. Run: py lang/translate.py <extract file>
# Written by an AI language model, best effort. Keyed by the English text (tools/lang_extract.py output over src/);
# a text missing here stops the run with its name, so new strings cannot shift the others.
import sys, os
here = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(here, '..', '..', 'tools'))
from lang_write import write, entries

T = {
 'fr': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   'Gisements non exploités sur {0} (sans extracteur, pas entièrement enfouis sous les fondations) :',
  'This planet has no ore veins.':
   "Cette planète n'a pas de filons.",
  'All':
   'Tout',
  'None':
   'Aucun',
  'Place beacons ({0})':
   'Placer les balises ({0})',
  'Remove beacons ({0})':
   'Retirer les balises ({0})',
  'Close':
   'Fermer',
  '{0} to mark':
   '{0} à marquer',
  '{0} marked':
   '{0} marqués',
  '{0} buried':
   '{0} enfouis',
  '{0} mined':
   '{0} exploités',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins : erreur, voir le journal BepInEx.',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins : balise holographique introuvable.',
  'Unmined: {0}':
   'Non exploité : {0}',
  '{0} nodes open, {1} buried':
   '{0} nœuds libres, {1} enfouis',
  '{0} nodes':
   '{0} nœuds',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins : rien à marquer sur {0} ({1} gisements exploités, {2} enfouis',
  ', {0} already marked':
   ', {0} déjà marqués',
  ', {0} with no free spot':
   ', {0} sans place libre',
  ').':
   ').',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins : {0} gisements non exploités marqués sur {1}',
  '; {0} ghosts wait for Holo Beacons':
   ' ; {0} fantômes attendent des balises holographiques',
  '; {0} patches had no free spot':
   ' ; {0} gisements sans place libre',
  '.':
   '.',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins : aucune balise de ce mod sur {0}.',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   "Dans l'inventaire : {0} balises holographiques, {1} sous-stations satellites (une de chaque par gisement)",
  ', each with a Satellite Substation ({0})':
   ', chacun avec une sous-station satellite ({0})',
  '; {0} ghosts wait for Satellite Substations':
   ' ; {0} fantômes attendent des sous-stations satellites',
  '; {0} beacons had no room for a substation':
   ' ; {0} balises sans place pour une sous-station',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins : {0} balises et {1} sous-stations retirées sur {2}.',
 },
 'de': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   'Unabgebaute Erzvorkommen auf {0} (kein Bergbau, nicht ganz unter Fundament begraben):',
  'This planet has no ore veins.':
   'Dieser Planet hat keine Erzadern.',
  'All':
   'Alle',
  'None':
   'Keine',
  'Place beacons ({0})':
   'Leuchtfeuer setzen ({0})',
  'Remove beacons ({0})':
   'Leuchtfeuer entfernen ({0})',
  'Close':
   'Schließen',
  '{0} to mark':
   '{0} zu markieren',
  '{0} marked':
   '{0} markiert',
  '{0} buried':
   '{0} begraben',
  '{0} mined':
   '{0} abgebaut',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins: Fehler, siehe BepInEx-Log.',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins: Holo-Leuchtfeuer nicht gefunden.',
  'Unmined: {0}':
   'Unabgebaut: {0}',
  '{0} nodes open, {1} buried':
   '{0} Knoten frei, {1} begraben',
  '{0} nodes':
   '{0} Knoten',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins: nichts zu markieren auf {0} ({1} Vorkommen abgebaut, {2} begraben',
  ', {0} already marked':
   ', {0} schon markiert',
  ', {0} with no free spot':
   ', {0} ohne freien Platz',
  ').':
   ').',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins: {0} unabgebaute Vorkommen auf {1} markiert',
  '; {0} ghosts wait for Holo Beacons':
   '; {0} Geisterbauten warten auf Holo-Leuchtfeuer',
  '; {0} patches had no free spot':
   '; {0} Vorkommen ohne freien Platz',
  '.':
   '.',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins: keine Leuchtfeuer dieses Mods auf {0}.',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   'Im Inventar: {0} Holo-Leuchtfeuer, {1} Satelliten-Umspannwerke (je eines pro Vorkommen)',
  ', each with a Satellite Substation ({0})':
   ', jeweils mit einem Satelliten-Umspannwerk ({0})',
  '; {0} ghosts wait for Satellite Substations':
   '; {0} Geisterbauten warten auf Satelliten-Umspannwerke',
  '; {0} beacons had no room for a substation':
   '; bei {0} Leuchtfeuern kein Platz für ein Umspannwerk',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins: {0} Leuchtfeuer und {1} Umspannwerke auf {2} entfernt.',
 },
 'es': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   'Yacimientos sin explotar en {0} (sin minero, no del todo enterrados bajo cimientos):',
  'This planet has no ore veins.':
   'Este planeta no tiene vetas.',
  'All':
   'Todos',
  'None':
   'Ninguno',
  'Place beacons ({0})':
   'Colocar balizas ({0})',
  'Remove beacons ({0})':
   'Quitar balizas ({0})',
  'Close':
   'Cerrar',
  '{0} to mark':
   '{0} por marcar',
  '{0} marked':
   '{0} marcados',
  '{0} buried':
   '{0} enterrados',
  '{0} mined':
   '{0} explotados',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins: error, mira el registro de BepInEx.',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins: no se encontró la baliza holográfica.',
  'Unmined: {0}':
   'Sin explotar: {0}',
  '{0} nodes open, {1} buried':
   '{0} nodos libres, {1} enterrados',
  '{0} nodes':
   '{0} nodos',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins: nada que marcar en {0} ({1} yacimientos explotados, {2} enterrados',
  ', {0} already marked':
   ', {0} ya marcados',
  ', {0} with no free spot':
   ', {0} sin sitio libre',
  ').':
   ').',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins: {0} yacimientos sin explotar marcados en {1}',
  '; {0} ghosts wait for Holo Beacons':
   '; {0} fantasmas esperan balizas holográficas',
  '; {0} patches had no free spot':
   '; {0} yacimientos sin sitio libre',
  '.':
   '.',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins: ninguna baliza de este mod en {0}.',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   'En el inventario: {0} balizas holográficas, {1} subestaciones satélite (una de cada por yacimiento)',
  ', each with a Satellite Substation ({0})':
   ', cada uno con una subestación satélite ({0})',
  '; {0} ghosts wait for Satellite Substations':
   '; {0} fantasmas esperan subestaciones satélite',
  '; {0} beacons had no room for a substation':
   '; {0} balizas sin sitio para una subestación',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins: {0} balizas y {1} subestaciones retiradas en {2}.',
 },
 'ja': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   '{0} の未採掘の鉱床（採掘機なし、全部が基礎に埋められてはいない）：',
  'This planet has no ore veins.':
   'この惑星には鉱脈がありません。',
  'All':
   'すべて',
  'None':
   'なし',
  'Place beacons ({0})':
   'ビーコンを設置（{0}）',
  'Remove beacons ({0})':
   'ビーコンを撤去（{0}）',
  'Close':
   '閉じる',
  '{0} to mark':
   '印付け待ち {0}',
  '{0} marked':
   '印付け済み {0}',
  '{0} buried':
   '埋設 {0}',
  '{0} mined':
   '採掘中 {0}',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins：エラー。BepInEx ログを確認してください。',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins：ホロビーコンが見つかりません。',
  'Unmined: {0}':
   '未採掘：{0}',
  '{0} nodes open, {1} buried':
   '鉱脈 {0} 個が露出、{1} 個が埋設',
  '{0} nodes':
   '鉱脈 {0} 個',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins：{0} に印を付ける鉱床はありません（採掘中 {1} 箇所、埋設 {2} 箇所',
  ', {0} already marked':
   '、印付け済み {0} 箇所',
  ', {0} with no free spot':
   '、空き場所なし {0} 箇所',
  ').':
   '）。',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins：{1} の未採掘鉱床 {0} 箇所に印を付けました',
  '; {0} ghosts wait for Holo Beacons':
   '、{0} 個のゴーストがホロビーコンを待っています',
  '; {0} patches had no free spot':
   '、{0} 箇所は空き場所なし',
  '.':
   '。',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins：{0} にはこの MOD のビーコンがありません。',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   'インベントリ：ホロビーコン {0} 個、サテライト変電所 {1} 基（鉱床ごとに各 1 つ）',
  ', each with a Satellite Substation ({0})':
   '、それぞれにサテライト変電所付き（{0}）',
  '; {0} ghosts wait for Satellite Substations':
   '、{0} 個のゴーストがサテライト変電所を待っています',
  '; {0} beacons had no room for a substation':
   '、{0} 個のビーコンは変電所を置く場所なし',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins：{2} のビーコン {0} 個と変電所 {1} 基を撤去しました。',
 },
 'ko': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   '{0}의 미채굴 광맥(채굴기 없음, 전부 기초에 묻히지는 않음):',
  'This planet has no ore veins.':
   '이 행성에는 광맥이 없습니다.',
  'All':
   '전체',
  'None':
   '없음',
  'Place beacons ({0})':
   '비콘 설치 ({0})',
  'Remove beacons ({0})':
   '비콘 제거 ({0})',
  'Close':
   '닫기',
  '{0} to mark':
   '표시할 곳 {0}',
  '{0} marked':
   '표시됨 {0}',
  '{0} buried':
   '묻힘 {0}',
  '{0} mined':
   '채굴 중 {0}',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins: 오류, BepInEx 로그를 확인하세요.',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins: 홀로 비콘을 찾을 수 없습니다.',
  'Unmined: {0}':
   '미채굴: {0}',
  '{0} nodes open, {1} buried':
   '광맥 {0}개 노출, {1}개 묻힘',
  '{0} nodes':
   '광맥 {0}개',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins: {0}에 표시할 광맥이 없습니다(채굴 중 {1}곳, 묻힘 {2}곳',
  ', {0} already marked':
   ', 이미 표시됨 {0}곳',
  ', {0} with no free spot':
   ', 빈자리 없음 {0}곳',
  ').':
   ').',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins: {1}의 미채굴 광맥 {0}곳을 표시했습니다',
  '; {0} ghosts wait for Holo Beacons':
   '; 고스트 {0}개가 홀로 비콘을 기다립니다',
  '; {0} patches had no free spot':
   '; {0}곳은 빈자리 없음',
  '.':
   '.',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins: {0}에 이 모드의 비콘이 없습니다.',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   '인벤토리: 홀로 비콘 {0}개, 위성 변전소 {1}개 (광맥마다 하나씩)',
  ', each with a Satellite Substation ({0})':
   ', 각각 위성 변전소 포함 ({0})',
  '; {0} ghosts wait for Satellite Substations':
   '; 고스트 {0}개가 위성 변전소를 기다립니다',
  '; {0} beacons had no room for a substation':
   '; 비콘 {0}개는 변전소 놓을 자리 없음',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins: {2}의 비콘 {0}개와 변전소 {1}개를 제거했습니다.',
 },
 'ru': {
  'WaldoVeins':
   'WaldoVeins',
  'Unmined ore patches on {0} (no miner, not all buried by foundation):':
   'Недобываемые месторождения на {0} (без добытчиков, не целиком погребены под фундаментом):',
  'This planet has no ore veins.':
   'На этой планете нет рудных жил.',
  'All':
   'Все',
  'None':
   'Ни одного',
  'Place beacons ({0})':
   'Поставить маяки ({0})',
  'Remove beacons ({0})':
   'Убрать маяки ({0})',
  'Close':
   'Закрыть',
  '{0} to mark':
   'отметить: {0}',
  '{0} marked':
   'отмечено: {0}',
  '{0} buried':
   'погребено: {0}',
  '{0} mined':
   'добывается: {0}',
  ' · ':
   ' · ',
  'WaldoVeins: error, see the BepInEx log.':
   'WaldoVeins: ошибка, см. журнал BepInEx.',
  'WaldoVeins: Holo Beacon not found.':
   'WaldoVeins: голографический маяк не найден.',
  'Unmined: {0}':
   'Не добывается: {0}',
  '{0} nodes open, {1} buried':
   'открытых узлов: {0}, погребено: {1}',
  '{0} nodes':
   'узлов: {0}',
  'WaldoVeins: nothing to mark on {0} ({1} patches mined, {2} buried':
   'WaldoVeins: на {0} нечего отмечать (добывается месторождений: {1}, погребено: {2}',
  ', {0} already marked':
   ', уже отмечено: {0}',
  ', {0} with no free spot':
   ', без свободного места: {0}',
  ').':
   ').',
  'WaldoVeins: {0} unmined patches marked on {1}':
   'WaldoVeins: на {1} отмечено недобываемых месторождений: {0}',
  '; {0} ghosts wait for Holo Beacons':
   '; призраков ждут голографические маяки: {0}',
  '; {0} patches had no free spot':
   '; месторождений без свободного места: {0}',
  '.':
   '.',
  "WaldoVeins: none of this mod's beacons on {0}.":
   'WaldoVeins: маяков этого мода на {0} нет.',
  'In inventory: {0} Holo Beacons, {1} Satellite Substations (one of each per patch)':
   'В инвентаре: голографических маяков {0}, спутниковых подстанций {1} (по одной на месторождение)',
  ', each with a Satellite Substation ({0})':
   ', у каждого спутниковая подстанция ({0})',
  '; {0} ghosts wait for Satellite Substations':
   '; призраков, ждущих спутниковые подстанции: {0}',
  '; {0} beacons had no room for a substation':
   '; маяков без места для подстанции: {0}',
  'WaldoVeins: removed {0} beacons and {1} substations on {2}.':
   'WaldoVeins: на {2} убрано маяков: {0}, подстанций: {1}.',
 },
}

HEADER = {
 'fr': '# WaldoVeins - français. Traduit par un modèle de langage IA, au mieux.',
 'de': '# WaldoVeins - Deutsch. Von einem KI-Sprachmodell übersetzt, nach bestem Bemühen.',
 'es': '# WaldoVeins - español. Traducido por un modelo de lenguaje de IA, lo mejor posible.',
 'ja': '# WaldoVeins - 日本語。AI 言語モデルによる翻訳（ベストエフォート）。',
 'ko': '# WaldoVeins - 한국어. AI 언어 모델 번역(최선을 다한 번역).',
 'ru': '# WaldoVeins - русский. Переведено языковой моделью ИИ, насколько возможно.',
}

ens = entries(sys.argv[1])
for code, d in T.items():
    missing = [e for e in ens if e not in d]
    if missing: sys.exit(f'{code}: no translation for: {missing}')
    write(sys.argv[1], os.path.join(here, code + '.txt'), [d[e] for e in ens], HEADER[code])
