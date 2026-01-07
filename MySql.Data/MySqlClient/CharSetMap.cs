using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005D RID: 93
	internal class CharSetMap
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x0001B584 File Offset: 0x0001A584
		static CharSetMap()
		{
			CharSetMap.InitializeMapping();
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001B58C File Offset: 0x0001A58C
		public static CharacterSet GetChararcterSet(DBVersion version, string CharSetName)
		{
			CharacterSet characterSet = CharSetMap.mapping[CharSetName];
			if (characterSet == null)
			{
				throw new MySqlException("Character set '" + CharSetName + "' is not supported");
			}
			return characterSet;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001B5C0 File Offset: 0x0001A5C0
		public static Encoding GetEncoding(DBVersion version, string CharSetName)
		{
			Encoding encoding;
			try
			{
				CharacterSet chararcterSet = CharSetMap.GetChararcterSet(version, CharSetName);
				encoding = Encoding.GetEncoding(chararcterSet.name);
			}
			catch (NotSupportedException)
			{
				encoding = Encoding.GetEncoding(0);
			}
			return encoding;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001B600 File Offset: 0x0001A600
		private static void InitializeMapping()
		{
			CharSetMap.LoadCharsetMap();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001B608 File Offset: 0x0001A608
		private static void LoadCharsetMap()
		{
			CharSetMap.mapping = new Dictionary<string, CharacterSet>();
			CharSetMap.mapping.Add("latin1", new CharacterSet("latin1", 1));
			CharSetMap.mapping.Add("big5", new CharacterSet("big5", 2));
			CharSetMap.mapping.Add("dec8", CharSetMap.mapping["latin1"]);
			CharSetMap.mapping.Add("cp850", new CharacterSet("ibm850", 1));
			CharSetMap.mapping.Add("hp8", CharSetMap.mapping["latin1"]);
			CharSetMap.mapping.Add("koi8r", new CharacterSet("koi8-u", 1));
			CharSetMap.mapping.Add("latin2", new CharacterSet("latin2", 1));
			CharSetMap.mapping.Add("swe7", CharSetMap.mapping["latin1"]);
			CharSetMap.mapping.Add("ujis", new CharacterSet("EUC-JP", 3));
			CharSetMap.mapping.Add("eucjpms", CharSetMap.mapping["ujis"]);
			CharSetMap.mapping.Add("sjis", new CharacterSet("sjis", 2));
			CharSetMap.mapping.Add("cp932", CharSetMap.mapping["sjis"]);
			CharSetMap.mapping.Add("hebrew", new CharacterSet("hebrew", 1));
			CharSetMap.mapping.Add("tis620", new CharacterSet("windows-874", 1));
			CharSetMap.mapping.Add("euckr", new CharacterSet("euc-kr", 2));
			CharSetMap.mapping.Add("euc_kr", CharSetMap.mapping["euckr"]);
			CharSetMap.mapping.Add("koi8u", new CharacterSet("koi8-u", 1));
			CharSetMap.mapping.Add("koi8_ru", CharSetMap.mapping["koi8u"]);
			CharSetMap.mapping.Add("gb2312", new CharacterSet("gb2312", 2));
			CharSetMap.mapping.Add("gbk", CharSetMap.mapping["gb2312"]);
			CharSetMap.mapping.Add("greek", new CharacterSet("greek", 1));
			CharSetMap.mapping.Add("cp1250", new CharacterSet("windows-1250", 1));
			CharSetMap.mapping.Add("win1250", CharSetMap.mapping["cp1250"]);
			CharSetMap.mapping.Add("latin5", new CharacterSet("latin5", 1));
			CharSetMap.mapping.Add("armscii8", CharSetMap.mapping["latin1"]);
			CharSetMap.mapping.Add("utf8", new CharacterSet("utf-8", 3));
			CharSetMap.mapping.Add("ucs2", new CharacterSet("UTF-16BE", 2));
			CharSetMap.mapping.Add("cp866", new CharacterSet("cp866", 1));
			CharSetMap.mapping.Add("keybcs2", CharSetMap.mapping["latin1"]);
			CharSetMap.mapping.Add("macce", new CharacterSet("x-mac-ce", 1));
			CharSetMap.mapping.Add("macroman", new CharacterSet("x-mac-romanian", 1));
			CharSetMap.mapping.Add("cp852", new CharacterSet("ibm852", 2));
			CharSetMap.mapping.Add("latin7", new CharacterSet("iso-8859-7", 1));
			CharSetMap.mapping.Add("cp1251", new CharacterSet("windows-1251", 1));
			CharSetMap.mapping.Add("win1251ukr", CharSetMap.mapping["cp1251"]);
			CharSetMap.mapping.Add("cp1251csas", CharSetMap.mapping["cp1251"]);
			CharSetMap.mapping.Add("cp1251cias", CharSetMap.mapping["cp1251"]);
			CharSetMap.mapping.Add("win1251", CharSetMap.mapping["cp1251"]);
			CharSetMap.mapping.Add("cp1256", new CharacterSet("cp1256", 1));
			CharSetMap.mapping.Add("cp1257", new CharacterSet("windows-1257", 1));
			CharSetMap.mapping.Add("ascii", new CharacterSet("us-ascii", 1));
			CharSetMap.mapping.Add("usa7", CharSetMap.mapping["ascii"]);
			CharSetMap.mapping.Add("binary", CharSetMap.mapping["ascii"]);
			CharSetMap.mapping.Add("latin3", new CharacterSet("latin3", 1));
			CharSetMap.mapping.Add("latin4", new CharacterSet("latin4", 1));
			CharSetMap.mapping.Add("latin1_de", new CharacterSet("iso-8859-1", 1));
			CharSetMap.mapping.Add("german1", new CharacterSet("iso-8859-1", 1));
			CharSetMap.mapping.Add("danish", new CharacterSet("iso-8859-1", 1));
			CharSetMap.mapping.Add("czech", new CharacterSet("iso-8859-2", 1));
			CharSetMap.mapping.Add("hungarian", new CharacterSet("iso-8859-2", 1));
			CharSetMap.mapping.Add("croat", new CharacterSet("iso-8859-2", 1));
			CharSetMap.mapping.Add("latvian", new CharacterSet("iso-8859-13", 1));
			CharSetMap.mapping.Add("latvian1", new CharacterSet("iso-8859-13", 1));
			CharSetMap.mapping.Add("estonia", new CharacterSet("iso-8859-13", 1));
			CharSetMap.mapping.Add("dos", new CharacterSet("ibm437", 1));
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001BBFC File Offset: 0x0001ABFC
		internal static void InitCollections(MySqlConnection connection)
		{
			CharSetMap.defaultCollations = new Dictionary<string, string>();
			CharSetMap.maxLengths = new Dictionary<string, int>();
			MySqlCommand mySqlCommand = new MySqlCommand("SHOW CHARSET", connection);
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				while (mySqlDataReader.Read())
				{
					CharSetMap.defaultCollations.Add(mySqlDataReader.GetString(0), mySqlDataReader.GetString(2));
					CharSetMap.maxLengths.Add(mySqlDataReader.GetString(0), Convert.ToInt32(mySqlDataReader.GetValue(3)));
				}
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001BC8C File Offset: 0x0001AC8C
		internal static string GetDefaultCollation(string charset, MySqlConnection connection)
		{
			if (CharSetMap.defaultCollations == null)
			{
				CharSetMap.InitCollections(connection);
			}
			if (!CharSetMap.defaultCollations.ContainsKey(charset))
			{
				return null;
			}
			return CharSetMap.defaultCollations[charset];
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001BCB5 File Offset: 0x0001ACB5
		internal static int GetMaxLength(string charset, MySqlConnection connection)
		{
			if (CharSetMap.maxLengths == null)
			{
				CharSetMap.InitCollections(connection);
			}
			if (!CharSetMap.maxLengths.ContainsKey(charset))
			{
				return 1;
			}
			return CharSetMap.maxLengths[charset];
		}

		// Token: 0x040002FF RID: 767
		private static Dictionary<string, string> defaultCollations;

		// Token: 0x04000300 RID: 768
		private static Dictionary<string, int> maxLengths;

		// Token: 0x04000301 RID: 769
		private static Dictionary<string, CharacterSet> mapping;
	}
}
