$d='C:\Monsterpatch_Dumps\uabea-windows'; $g='C:\Program Files (x86)\Steam\steamapps\common\Monsterpatch\Monsterpatch_Data'; Add-Type -Path "$d\AssetsTools.NET.dll"; Add-Type -Path "$d\Mono.Cecil.dll"; Add-Type -Path "$d\AssetsTools.NET.MonoCecil.dll"; $m=[AssetsTools.NET.Extra.AssetsManager]::new(); $null=$m.LoadClassPackage("$d\classdata.tpk"); $m.MonoTempGenerator=[AssetsTools.NET.Extra.MonoCecilTempGenerator]::new("$g\Managed"); $f=$m.LoadAssetsFile("$g\sharedassets1.assets",$true); $null=$m.LoadClassDatabaseFromPackage($f.file.Metadata.UnityVersion)
foreach($id in 21577,21580,21584,21585,21586,21595,21598,21599,21609){
$v=$m.GetBaseField($f,[long]$id,[AssetsTools.NET.Extra.AssetReadFlags]::None)
$v['m_Name'].AsString
foreach($slot in $v['monTeam']['Array'].Children){
$mid=$slot['monScriptableObject']['m_PathID'].AsLong
if($mid -ne 0){$mon=$m.GetBaseField($f,$mid,[AssetsTools.NET.Extra.AssetReadFlags]::None); "  $($mon['m_Name'].AsString) Lv $($slot['level'].AsInt)"}
}}
