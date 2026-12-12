using System.Security.Cryptography;
using PluseCare.Models;
namespace PluseCare.Services;
public sealed class ScannerService {
 public async Task<List<ScanItem>> ScanAsync(string[] roots, IProgress<string>? progress, CancellationToken token) =>
 await Task.Run(() => {
  var output = new List<ScanItem>(); var files = new List<FileInfo>();
  foreach (var root in roots.Where(Directory.Exists)) {
   progress?.Report("Finding files in " + root);
   try { foreach (var p in Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories=true, IgnoreInaccessible=true, AttributesToSkip=FileAttributes.ReparsePoint })) { token.ThrowIfCancellationRequested(); try { files.Add(new FileInfo(p)); } catch {} } } catch {}
  }
  var groups = new Dictionary<long,List<FileInfo>>();
  foreach (var f in files) {
   token.ThrowIfCancellationRequested();
   try {
    if (!f.Exists || IsProtected(f.FullName)) continue;
    var path=f.FullName;
    bool temp=path.Contains("\\Temp\\",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".tmp",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".temp",StringComparison.OrdinalIgnoreCase);
    bool cache=path.Contains("\\Cache\\",StringComparison.OrdinalIgnoreCase)||path.Contains("\\INetCache\\",StringComparison.OrdinalIgnoreCase);
    if(temp||cache) output.Add(new ScanItem{FullPath=path,Name=f.Name,SizeBytes=f.Length,Category=temp?ScanCategory.Temporary:ScanCategory.Cache});
    if(f.Length>=500L*1024*1024) output.Add(new ScanItem{FullPath=path,Name=f.Name,SizeBytes=f.Length,Category=ScanCategory.LargeFile});
    if(!groups.ContainsKey(f.Length)) groups[f.Length]=new(); groups[f.Length].Add(f);
   } catch {}
  }
  foreach(var group in groups.Values.Where(x=>x.Count>1)) {
   var hashes=new Dictionary<string,List<FileInfo>>();
   foreach(var f in group) {
    token.ThrowIfCancellationRequested();
    try { progress?.Report("Checking duplicate: "+f.Name); using var s=new FileStream(f.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete); var h=Convert.ToHexString(SHA256.HashData(s)); if(!hashes.ContainsKey(h)) hashes[h]=new(); hashes[h].Add(f); } catch {}
   }
   foreach(var same in hashes.Values.Where(x=>x.Count>1)) { var id=Guid.NewGuid().ToString("N"); foreach(var f in same) output.Add(new ScanItem{FullPath=f.FullName,Name=f.Name,SizeBytes=f.Length,Category=ScanCategory.Duplicate,GroupKey=id}); }
  }
  return output.OrderByDescending(x=>x.SizeBytes).ToList();
 },token);
 static bool IsProtected(string p) {
  var win=Environment.GetFolderPath(Environment.SpecialFolder.Windows);
  var pf=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
  var pf86=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
  return p.StartsWith(win,StringComparison.OrdinalIgnoreCase)||p.StartsWith(pf,StringComparison.OrdinalIgnoreCase)||(!string.IsNullOrEmpty(pf86)&&p.StartsWith(pf86,StringComparison.OrdinalIgnoreCase));
 }
}
