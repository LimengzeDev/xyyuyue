using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip;

namespace YuYue.Common
{
	// Token: 0x02000025 RID: 37
	public class ZipHelper
	{
		// Token: 0x060001FB RID: 507 RVA: 0x00012F70 File Offset: 0x00011170
		public static void CreateZip(string sourceFilePath, string destinationZipFilePath)
		{
			if (sourceFilePath[sourceFilePath.Length - 1] != Path.DirectorySeparatorChar)
			{
				sourceFilePath += Path.DirectorySeparatorChar.ToString();
			}
			ZipOutputStream zipStream = new ZipOutputStream(File.Create(destinationZipFilePath));
			zipStream.SetLevel(6);
			ZipHelper.CreateZipFiles(sourceFilePath, zipStream);
			zipStream.Finish();
			zipStream.Close();
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00012FD0 File Offset: 0x000111D0
		public static void PackFiles(string filename, string directory)
		{
			try
			{
				new FastZip
				{
					CreateEmptyDirectories = true
				}.CreateZip(filename, directory, true, "");
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001300C File Offset: 0x0001120C
		private static void CreateZipFiles(string sourceFilePath, ZipOutputStream zipStream)
		{
			Crc32 crc = new Crc32();
			foreach (string file in Directory.GetFileSystemEntries(sourceFilePath))
			{
				if (Directory.Exists(file))
				{
					ZipHelper.CreateZipFiles(file, zipStream);
				}
				else
				{
					FileStream fileStream = File.OpenRead(file);
					byte[] buffer = new byte[fileStream.Length];
					fileStream.Read(buffer, 0, buffer.Length);
					ZipEntry entry = new ZipEntry(file.Substring(sourceFilePath.LastIndexOf("\\") + 1));
					entry.DateTime = DateTime.Now;
					entry.Size = fileStream.Length;
					fileStream.Close();
					crc.Reset();
					crc.Update(buffer);
					entry.Crc = crc.Value;
					zipStream.PutNextEntry(entry);
					zipStream.Write(buffer, 0, buffer.Length);
				}
			}
		}
	}
}
