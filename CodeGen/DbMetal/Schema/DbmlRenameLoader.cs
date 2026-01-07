using System;
using System.IO;
using System.Xml.Serialization;

namespace DbMetal.Schema
{
	// Token: 0x02000020 RID: 32
	public static class DbmlRenameLoader
	{
		// Token: 0x06000146 RID: 326 RVA: 0x0000BCA8 File Offset: 0x00009EA8
		public static DbmlRename Load(Stream stream)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DbmlRename));
			return (DbmlRename)xmlSerializer.Deserialize(stream);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		public static DbmlRename Load(string path)
		{
			DbmlRename result;
			using (FileStream fileStream = File.OpenRead(path))
			{
				result = DbmlRenameLoader.Load(fileStream);
			}
			return result;
		}
	}
}
