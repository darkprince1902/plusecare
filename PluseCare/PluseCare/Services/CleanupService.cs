using System.IO;
using Microsoft.VisualBasic.FileIO;
using PluseCare.Models;
namespace PluseCare.Services;
public sealed class CleanupService {
 public int MoveToRecycleBin(IEnumerable<ScanItem> items) {
  int count=0;
  foreach(var item in items) try { if(File.Exists(item.FullPath)) { FileSystem.DeleteFile(item.FullPath,UIOption.OnlyErrorDialogs,RecycleOption.SendToRecycleBin); count++; } } catch {}
  return count;
 }
}
