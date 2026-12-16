using System.IO;
using System.Text.Json;
namespace PdfDeBolsillo.Services;

/// <summary>Only appearance/language are stored, never document content or paths.</summary>
public static class AppPreferences
{
 public sealed record Preferences(bool Light=false,bool English=false);
 public static bool Enabled {get;set;}=true;
 public static string Folder => Environment.GetEnvironmentVariable("PDF_BOLSILLO_SETTINGS_DIR")
  ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PDF de Bolsillo");
 public static Preferences Read()
 {
  if(!Enabled)return new();
  try{return JsonSerializer.Deserialize<Preferences>(File.ReadAllText(Path.Combine(Folder,"appearance.json")))??new();}
  catch(IOException){return new();}catch(UnauthorizedAccessException){return new();}catch(JsonException){return new();}
 }
 public static void Save()
 {
  if(!Enabled)return;string? temporary=null;
  try{
   Directory.CreateDirectory(Folder);temporary=Path.Combine(Folder,Guid.NewGuid()+".tmp");
   File.WriteAllText(temporary,JsonSerializer.Serialize(new Preferences(VisualTheme.IsLight,Localizer.Current.IsEnglish)));
   File.Move(temporary,Path.Combine(Folder,"appearance.json"),true);temporary=null;
  }catch(IOException){}catch(UnauthorizedAccessException){}
  finally{if(temporary!=null)try{File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}}
 }
}
