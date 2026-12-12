namespace PluseCare.Models;
public enum ScanCategory { Temporary, Cache, Duplicate, LargeFile }
public sealed class ScanItem {
 public required string FullPath {get;init;}
 public required string Name {get;init;}
 public required long SizeBytes {get;init;}
 public required ScanCategory Category {get;init;}
 public string? GroupKey {get;init;}
 public bool IsSelected {get;set;}
 public string SizeText => SizeBytes < 1048576 ? $"{SizeBytes/1024d:N0} KB" : $"{SizeBytes/1048576d:N1} MB";
}
