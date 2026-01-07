using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public abstract class AstmBaseRecord : IAstmBaseRecord
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		protected AstmBaseRecord()
		{
			this.Rules = new AstmCodingRules();
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002074 File Offset: 0x00000274
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000208B File Offset: 0x0000028B
		public AstmCodingRules Rules { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002094 File Offset: 0x00000294
		public List<AstmField> AllAstmFields
		{
			get
			{
				return this.GetAllAstmField();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020AC File Offset: 0x000002AC
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020C3 File Offset: 0x000002C3
		public int RecordLength { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020CC File Offset: 0x000002CC
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020E3 File Offset: 0x000002E3
		public string DefaultValue { get; set; }

		// Token: 0x06000012 RID: 18 RVA: 0x00002114 File Offset: 0x00000314
		public void Parse(string baseRecord)
		{
			if (!string.IsNullOrEmpty(baseRecord))
			{
				string[] array = baseRecord.Split(new char[]
				{
					this.Rules.FieldDelimiter
				});
				for (int i = 0; i < array.Length; i++)
				{
					int i1 = i;
					IEnumerable<AstmField> source = from field in this.AllAstmFields
					where field.Index == i1
					select field;
					if (source.Any<AstmField>())
					{
						source.First<AstmField>().Data = array[i];
					}
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000021D4 File Offset: 0x000003D4
		public string Create()
		{
			List<string> list = new List<string>();
			for (int i = 0; i <= this.RecordLength; i++)
			{
				int i1 = i;
				IEnumerable<AstmField> source = from field in this.AllAstmFields
				where field.Index == i1
				select field;
				list.Add((!source.Any<AstmField>()) ? this.DefaultValue : source.First<AstmField>().Data);
			}
			string arg = string.Join(this.Rules.FieldDelimiter.ToString(CultureInfo.InvariantCulture), list.ToArray());
			return string.Format("{0}{1}", arg, this.Rules.EndOfRecordCharacter);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000022BC File Offset: 0x000004BC
		public void Parse(string[] allFields)
		{
			for (int i = 0; i < allFields.Length; i++)
			{
				int i1 = i;
				IEnumerable<AstmField> source = from field in this.AllAstmFields
				where field.Index == i1
				select field;
				if (source.Any<AstmField>())
				{
					source.First<AstmField>().Data = allFields[i];
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002394 File Offset: 0x00000594
		private List<AstmField> GetAllAstmField()
		{
			FieldInfo[] fields = base.GetType().GetFields();
			return (from info in fields
			where info.FieldType.FullName == typeof(AstmField).FullName
			orderby ((AstmField)info.GetValue(this)).Index
			select (AstmField)info.GetValue(this)).ToList<AstmField>();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002400 File Offset: 0x00000600
		public object Clone()
		{
			object result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, this);
				memoryStream.Position = 0L;
				result = binaryFormatter.Deserialize(memoryStream);
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002748 File Offset: 0x00000948
		public string Dump()
		{
			string result;
			try
			{
				FieldInfo[] fields = base.GetType().GetFields();
				var source = (from info in fields
				where info.FieldType.FullName == typeof(AstmField).FullName
				orderby ((AstmField)info.GetValue(this)).Index
				select new
				{
					Index = ((AstmField)info.GetValue(this)).Index.ToString(),
					PropertyName = info.Name,
					PropertyValue = ((AstmField)info.GetValue(this)).Data
				}).ToList();
				int maxPropertyName = (from f in source
				select f.PropertyName.Length).Max();
				maxPropertyName = ((maxPropertyName > 12) ? maxPropertyName : 12);
				int maxPropertyValue = (from f in source
				select f.PropertyValue.Length).Max();
				maxPropertyValue = ((maxPropertyValue > 13) ? maxPropertyValue : 13);
				string text = string.Format("{0}  {1}  {2}\r\n", "Index".PadRight(5, ' '), "PropertyName".PadRight(maxPropertyName, ' '), "PropertyValue".PadRight(maxPropertyValue, ' '));
				text = source.Aggregate(text, (string current, v) => current + string.Format("{0}  {1}  {2}\r\n", v.Index.PadRight(5, ' '), v.PropertyName.PadRight(maxPropertyName, ' '), v.PropertyValue.PadRight(maxPropertyValue, ' ')));
				result = text;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		public AstmField RecordType = new AstmField(0);
	}
}
