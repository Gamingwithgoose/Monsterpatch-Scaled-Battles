using System;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;

using UnityEngine;

public class EnemyScaling {
 static EnemyScaling P;
 ConfigEntry<bool> modEnabled, arch, boss, wizard, rival, story, evolve, items, tutorial;
 ConfigEntry<int> offset, sizeLevel, regularChance, rivalChance, bossChance;
 ConfigEntry<float> sizeStats;
 readonly ConfigFile Config = new ConfigFile(System.IO.Path.Combine(Paths.ConfigPath,"MonsterpatchEnemyScaling.cfg"),true); 
 readonly BepInEx.Logging.ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("EnemyScaling");
 EnemyScaling(){
 P=this;
 modEnabled=Config.Bind("General","Enabled",true);
 arch=Config.Bind("Categories","Archwizards",true); boss=Config.Bind("Categories","Bosses",true); wizard=Config.Bind("Categories","RegularWizardsAndGrunts",true); rival=Config.Bind("Categories","Rivals",true); story=Config.Bind("Categories","StoryTrainers",true);
 tutorial=Config.Bind("General","ProtectTutorial",true); evolve=Config.Bind("General","AutomaticEvolution",true); items=Config.Bind("General","HeldItems",true);
 offset=Config.Bind("Scaling","LevelOffset",0); sizeLevel=Config.Bind("Scaling","LevelsPerMissingMon",1); sizeStats=Config.Bind("Scaling","StatBonusPerMissingMon",0.10f);
 regularChance=Config.Bind("Items","RegularChance",25); rivalChance=Config.Bind("Items","RivalChance",50); bossChance=Config.Bind("Items","BossAndArchwizardChance",100);
  Logger.LogInfo("Enemy scaling loaded");
 }
 
 public static void AfterTeam(GameScript __instance){
 try { if(P==null) P=new EnemyScaling(); P.Apply(__instance); } catch(Exception e){UnityEngine.Debug.LogError(e);}
 }
 void Apply(GameScript g){
 if(!modEnabled.Value || !g.lastEncounterWasTrainer || g.curEnemyTrainer==null || g.curNPCObj==null || g.battleSystem==null) return;
 var t=g.curEnemyTrainer; string npc=g.curNPCObj.name;
 bool a=g.GetArchwizardCity(t)>=0, b=GameScript.IsBossTrainer(t), r=npc=="npcBestFriend", s=npc=="npcBenMarigold";
 if(tutorial.Value && t.trainerId==1) return;
 if(!(a?arch.Value:b?boss.Value:r?rival.Value:s?story.Value:wizard.Value)) return;
 var team=g.teamMon.Where(m=>m!=null && m.monScriptableObject!=null).ToArray();
 var enemies=g.battleSystem.enemyMon;
 var valid=enemies.Where(m=>m!=null && m.monScriptableObject!=null).ToArray();
 if(team.Length==0 || valid.Length==0)return;
 int diff=Math.Max(0,team.Length-valid.Length);
 int shift=Math.Max(0,Math.Min(100,team.Max(m=>m.curLevel)+Math.Max(0,Math.Min(10,sizeLevel.Value))*diff+Math.Max(-20,Math.Min(20,offset.Value)))-valid.Max(m=>m.curLevel));
 float factor=1+diff*Math.Max(0,Math.Min(0.5f,sizeStats.Value));
 var pool=g.itemScriptableObject.Where(i=>i!=null && i.kind==ItemKind.Held && i.holdEffect!=null).ToArray();
 int chance=Math.Max(0,Math.Min(100,(a||b?bossChance.Value:r?rivalChance.Value:regularChance.Value)+diff*10));
 var replacements=(Mon[])enemies.Clone();
 for(int i=0;i<enemies.Length;i++){
 var old=enemies[i]; if(old==null || old.monScriptableObject==null)continue;
 int level=Math.Max(old.curLevel,Math.Min(100,old.curLevel+shift));
 Mon m;
 if(evolve.Value) m=g.MonAtLevel(old.monScriptableObject,level,false);
 else {m=new Mon(old.monScriptableObject);m.curLevel=level;m.curExp=g.GetTotalExpForLevel(level);g.SetUniqueIDAndInitializeMon(m);m.isShiny=false;}
 m.statGrades=(int[])old.statGrades.Clone(); m.heldItem=old.heldItem; m.RefreshStatsWithLevelAndStuff(true);
 m.maxhp=Math.Max(1,Mathf.RoundToInt(m.maxhp*factor));m.hp=m.maxhp;
 m.atk=Mathf.RoundToInt(m.atk*factor);m.mag=Mathf.RoundToInt(m.mag*factor);m.def=Mathf.RoundToInt(m.def*factor);m.res=Mathf.RoundToInt(m.res*factor);
 if(items.Value && m.heldItem==null && pool.Length>0 && UnityEngine.Random.Range(0,100)<chance)m.heldItem=pool[UnityEngine.Random.Range(0,pool.Length)];
 replacements[i]=m;
 Logger.LogInfo(t.trainerName+": "+old.monScriptableObject.name+" L"+old.curLevel+" -> "+m.monScriptableObject.name+" L"+m.curLevel+" stats x"+factor+" item "+(m.heldItem==null?"none":m.heldItem.itemName));
 }
 Array.Copy(replacements,enemies,enemies.Length);
 }
}


