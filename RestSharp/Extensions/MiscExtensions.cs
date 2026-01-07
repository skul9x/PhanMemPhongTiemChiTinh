using System;
using System.IO;
using System.Text;

namespace RestSharp.Extensions
{
	// Token: 0x02000027 RID: 39
	public static class MiscExtensions
	{
		// Token: 0x0600014C RID: 332 RVA: 0x00005DAF File Offset: 0x00003FAF
		public static void SaveAs(this byte[] input, string path)
		{
			File.WriteAllBytes(path, input);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005DB8 File Offset: 0x00003FB8
		public static byte[] ReadAsBytes(this Stream input)
		{
			byte[] array = new byte[16384];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				int count;
				while ((count = input.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00005E18 File Offset: 0x00004018
		public static void CopyTo(this Stream input, Stream output)
		{
			byte[] array = new byte[32768];
			for (;;)
			{
				int num = input.Read(array, 0, array.Length);
				if (num <= 0)
				{
					break;
				}
				output.Write(array, 0, num);
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005E4C File Offset: 0x0000404C
		public static string AsString(this byte[] buffer)
		{
			if (buffer == null)
			{
				return "";
			}
			Encoding utf = Encoding.UTF8;
			return utf.GetString(buffer, 0, buffer.Length);
		}
	}
}
