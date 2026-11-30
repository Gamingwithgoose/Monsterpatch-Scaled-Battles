using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil;
using Mono.Cecil.Cil;
public static class ScalingPatcher {
 public static IEnumerable<string> TargetDLLs => new[]{"Assembly-CSharp.dll"};
 static string RuntimePath => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(ScalingPatcher).Assembly.Location),"..","plugins","MonsterpatchEnemyScaling","Monsterpatch_EnemyScaling_Runtime.dll"));
 public static void Finish(){if(File.Exists(RuntimePath)) Assembly.LoadFrom(RuntimePath);}
 public static void Patch(AssemblyDefinition assembly){
 if(!File.Exists(RuntimePath)){Console.WriteLine("[EnemyScaling] Runtime missing");return;}
 using(var runtime=AssemblyDefinition.ReadAssembly(RuntimePath)){
 var mod=assembly.MainModule;
 var m=mod.Types.Single(t=>t.Name=="GameScript").Methods.Single(x=>x.Name=="SetEnemyTeam" && x.HasBody && x.Parameters.Count==0 && !x.IsStatic);
 var helper=mod.ImportReference(runtime.MainModule.Types.Single(t=>t.Name=="EnemyScaling").Methods.Single(x=>x.Name=="AfterTeam"));
 if(m.Body.Instructions.Any(i=>i.Operand is MethodReference mr && mr.Name=="AfterTeam" && mr.DeclaringType.Name=="EnemyScaling"))return;
 var il=m.Body.GetILProcessor();
 foreach(var ret in m.Body.Instructions.Where(i=>i.OpCode==OpCodes.Ret).ToArray()){
 ret.OpCode=OpCodes.Ldarg_0;
 var call=il.Create(OpCodes.Call,helper); il.InsertAfter(ret,call); il.InsertAfter(call,il.Create(OpCodes.Ret));
 }
 m.Body.MaxStackSize=Math.Max(1,m.Body.MaxStackSize);
 Console.WriteLine("[EnemyScaling] SetEnemyTeam patched");
 }
 }
}
