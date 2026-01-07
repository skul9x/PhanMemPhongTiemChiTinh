using System;
using System.IO;

namespace Leadtools.Codecs
{
	// Token: 0x020001CD RID: 461
	internal static class FileTools
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x000167FC File Offset: 0x00015BFC
		public static void WriteStreamToFile(Stream stream, string fileName)
		{
			long position = stream.Position;
			FileStream fileStream = File.Create(fileName);
			try
			{
				byte[] array = new byte[32768];
				for (;;)
				{
					int num = stream.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					fileStream.Write(array, 0, num);
				}
			}
			finally
			{
				fileStream.Close();
				stream.Position = position;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00016868 File Offset: 0x00015C68
		public static void ReadFileToStream(string fileName, Stream stream)
		{
			long position = stream.Position;
			FileStream fileStream = File.OpenRead(fileName);
			try
			{
				byte[] array = new byte[32768];
				for (;;)
				{
					int num = fileStream.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					stream.Write(array, 0, num);
				}
			}
			finally
			{
				fileStream.Close();
				stream.Position = position;
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000168D4 File Offset: 0x00015CD4
		public static void SafeDeleteFile(string fileName)
		{
			if (File.Exists(fileName))
			{
				try
				{
					File.Delete(fileName);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
