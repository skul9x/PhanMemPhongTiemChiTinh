using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200002B RID: 43
	public class TimeLineField : JanusFieldBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00026770 File Offset: 0x00024970
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00026778 File Offset: 0x00024978
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0002677B File Offset: 0x0002497B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00026780 File Offset: 0x00024980
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.CompareTarget = (FieldCompareTarget)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒽᓊᓛᓐᓎᓝ"), typeof(FieldCompareTarget), FieldCompareTarget.Value);
			this.DataMemberMapping = (DataMemberMapping)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒶᓊᓙᓙᓒᓗᓐ"), typeof(DataMemberMapping), DataMemberMapping.Custom);
			if (this.a == DataMemberMapping.Custom)
			{
				this.DataMember = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			}
			this.GroupEmptyString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a("ᒑᓗᓘᓗᓎᒒ"));
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (TypeCode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒬᓘᓍᓎ"), typeof(TypeCode), TypeCode.String);
			PropertyValue propertyValue = info[global::a.a("ᒽᓢᓙᓎᒬᓘᓍᓎ")];
			this.Key = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.ItemsImage = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎ"), typeof(bool), false);
			this.DefaultGroupFormatMode = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseDefault);
			this.DefaultGroupFormatString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), null);
			this.DefaultGroupInterval = (GroupInterval)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(GroupInterval), GroupInterval.Value);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓊᓍᒸᓗᓕᓢ"), typeof(bool), false);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
			if (text != null && this.TypeCode == TypeCode.Object)
			{
				try
				{
					this.Type = Type.GetType(text);
					goto IL_2C6;
				}
				catch
				{
					this.a = null;
					goto IL_2C6;
				}
			}
			this.a = null;
			IL_2C6:
			this.HasValueList = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), typeof(bool), false);
			if (this.HasValueList)
			{
				info.DeserializeObject(global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.ValueList);
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00026AB0 File Offset: 0x00024CB0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.CompareTarget != FieldCompareTarget.Value)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒽᓊᓛᓐᓎᓝ"), this.CompareTarget);
			}
			if (this.DataMember != string.Empty)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.DataMember);
			}
			if (this.GroupEmptyString != global::a.a("ᒑᓗᓘᓗᓎᒒ"))
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐ"), this.GroupEmptyString);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.Key != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
			if (this.b)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.TypeCode != TypeCode.String)
			{
				info.AddValue(global::a.a("ᒽᓢᓙᓎᒬᓘᓍᓎ"), this.TypeCode);
			}
			if (this.TypeCode == TypeCode.Object && this.Type != typeof(object))
			{
				info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"), this.Type.FullName);
			}
			if (this.HasValueList)
			{
				info.AddValue(global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.HasValueList);
			}
			if (this.ValueList != null && this.ValueList.Count > 0)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.ValueList);
			}
			if (this.a != DataMemberMapping.Custom)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒶᓊᓙᓙᓒᓗᓐ"), this.a);
			}
			if (this.DefaultGroupFormatMode != FormatMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.DefaultGroupFormatMode);
			}
			if (this.ShouldSerializeDefaultGroupFormatString())
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.DefaultGroupFormatString);
			}
			if (this.DefaultGroupInterval != GroupInterval.Value)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.DefaultGroupInterval);
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), this.a);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒻᓎᓊᓍᒸᓗᓕᓢ"), this.a);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00026D4B File Offset: 0x00024F4B
		public TimeLineField(string dataMember) : base(dataMember)
		{
			this.Key = dataMember;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00026D81 File Offset: 0x00024F81
		public TimeLineField()
		{
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00026DAF File Offset: 0x00024FAF
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00026DBC File Offset: 0x00024FBC
		[Description("Determines how groups should be calculated")]
		[DefaultValue(GroupInterval.Value)]
		public GroupInterval DefaultGroupInterval
		{
			get
			{
				return JNSAI.a(base.BaseGroupInterval);
			}
			set
			{
				base.BaseGroupInterval = JNSAI.a(value);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00026DCA File Offset: 0x00024FCA
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x00026DD2 File Offset: 0x00024FD2
		[DefaultValue(true)]
		[Description("Indicates whether the casing should be ignored when comparing text.")]
		public bool CompareIgnoreCase
		{
			get
			{
				return base.BaseCompareIgnoreCase;
			}
			set
			{
				base.BaseCompareIgnoreCase = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00026DDB File Offset: 0x00024FDB
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00026DE8 File Offset: 0x00024FE8
		[Description("Determines how values will be formatted in total rows.")]
		public FormatMode DefaultGroupFormatMode
		{
			get
			{
				return JNSAI.a(base.BaseGroupFormatMode);
			}
			set
			{
				base.BaseGroupFormatMode = JNSAI.a(value);
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00026DF6 File Offset: 0x00024FF6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDefaultGroupFormatMode()
		{
			return this.DefaultGroupFormatMode != FormatMode.UseDefault;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00026E04 File Offset: 0x00025004
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDefaultGroupFormatMode()
		{
			this.DefaultGroupFormatMode = FormatMode.UseDefault;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00026E0D File Offset: 0x0002500D
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x00026E15 File Offset: 0x00025015
		[Description("The format to use when rendering group row values.")]
		public string DefaultGroupFormatString
		{
			get
			{
				return base.BaseGroupFormatString;
			}
			set
			{
				base.BaseGroupFormatString = value;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00026E1E File Offset: 0x0002501E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDefaultGroupFormatString()
		{
			return this.DefaultGroupFormatString != global::a.a("");
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00026E35 File Offset: 0x00025035
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDefaultGroupFormatString()
		{
			this.DefaultGroupFormatString = global::a.a("");
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00026E47 File Offset: 0x00025047
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x00026E62 File Offset: 0x00025062
		[DefaultValue(null)]
		[Description("Represents the string displayed in a group header row before the group row value.")]
		public string DefaultGroupPrefix
		{
			get
			{
				if (this.a == null)
				{
					return global::a.a("");
				}
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00026E7F File Offset: 0x0002507F
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x00026E87 File Offset: 0x00025087
		[Description("Indicates the name of a property in the data source from which the field gets its data.")]
		[DefaultValue("")]
		public string DataMember
		{
			get
			{
				return base.BaseDataMember;
			}
			set
			{
				this.a = DataMemberMapping.Custom;
				base.BaseDataMember = value;
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00026E97 File Offset: 0x00025097
		internal TimeLineFieldCollection a()
		{
			return (TimeLineFieldCollection)base.BaseParentCollection;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00026EA4 File Offset: 0x000250A4
		internal void a(TimeLineFieldCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00026EAD File Offset: 0x000250AD
		private void a()
		{
			if (this.a() != null)
			{
				this.a().a(this, EditType.Change);
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00026EC4 File Offset: 0x000250C4
		private void b()
		{
			if (this.a() != null)
			{
				this.a().TimeLine.Invalidate();
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00026EE0 File Offset: 0x000250E0
		internal void c()
		{
			if (this.a() != null)
			{
				foreach (object obj in this.TimeLine.Groups)
				{
					TimeLineGroup timeLineGroup = (TimeLineGroup)obj;
					if (timeLineGroup.Field == this)
					{
						this.b();
						break;
					}
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00026F50 File Offset: 0x00025150
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00026F5D File Offset: 0x0002515D
		[DefaultValue(FieldCompareTarget.Value)]
		[Description("Indicates whether sort, find and filter operations sholud be done against the value or the display text of an item")]
		public FieldCompareTarget CompareTarget
		{
			get
			{
				return JNSAI.a(base.BaseCompareTarget);
			}
			set
			{
				base.BaseCompareTarget = JNSAI.a(value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00026F6B File Offset: 0x0002516B
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00026F73 File Offset: 0x00025173
		[DefaultValue("(none)")]
		[Description("Represents the text displayed in a group row when the value grouped is an empty string or null.")]
		public string GroupEmptyString
		{
			get
			{
				return base.BaseGroupEmptyString;
			}
			set
			{
				base.BaseGroupEmptyString = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00026F7C File Offset: 0x0002517C
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00026F84 File Offset: 0x00025184
		[DefaultValue(false)]
		public bool ReadOnly
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00026F8D File Offset: 0x0002518D
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00026F95 File Offset: 0x00025195
		[DefaultValue(DataMemberMapping.Custom)]
		[Description("Specifies to which property of a TimeLineItem the field is bound to.")]
		public DataMemberMapping DataMemberMapping
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00026FB0 File Offset: 0x000251B0
		internal void d()
		{
			if (this.TimeLine != null)
			{
				switch (this.a)
				{
				case DataMemberMapping.StartTimeMember:
					base.BaseDataMember = this.TimeLine.v();
					return;
				case DataMemberMapping.EndTimeMember:
					base.BaseDataMember = this.TimeLine.x();
					return;
				case DataMemberMapping.DescriptionMember:
					base.BaseDataMember = this.TimeLine.z();
					return;
				case DataMemberMapping.Custom:
					break;
				case DataMemberMapping.EstimatedStartTimeMember:
					base.BaseDataMember = this.TimeLine.w();
					return;
				case DataMemberMapping.EstimatedEndTimeMember:
					base.BaseDataMember = this.TimeLine.y();
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00027044 File Offset: 0x00025244
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0002704C File Offset: 0x0002524C
		[DefaultValue(TypeCode.String)]
		[Description("Represents the TypeCode of the values in the field.")]
		public TypeCode TypeCode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.TimeLine != null && !this.TimeLine.s())
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓖᓘᓍᓎᒉᓊᓗᓍᒉᓋᓎᓏᓘᓛᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᒉᓒᓜᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
				}
				this.a = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0002707C File Offset: 0x0002527C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x000271EC File Offset: 0x000253EC
		[Browsable(false)]
		public Type Type
		{
			get
			{
				TypeCode typeCode = this.a;
				if (this.TimeLine != null && !this.TimeLine.s() && base.BasePropertyDescriptor != null)
				{
					return base.BasePropertyDescriptor.PropertyType;
				}
				if (typeCode != TypeCode.Object)
				{
					switch (typeCode)
					{
					case TypeCode.Empty:
						return null;
					case TypeCode.DBNull:
						return typeof(DBNull);
					case TypeCode.Boolean:
						return typeof(bool);
					case TypeCode.Char:
						return typeof(char);
					case TypeCode.SByte:
						return typeof(sbyte);
					case TypeCode.Byte:
						return typeof(byte);
					case TypeCode.Int16:
						return typeof(short);
					case TypeCode.UInt16:
						return typeof(ushort);
					case TypeCode.Int32:
						return typeof(int);
					case TypeCode.UInt32:
						return typeof(uint);
					case TypeCode.Int64:
						return typeof(long);
					case TypeCode.UInt64:
						return typeof(ulong);
					case TypeCode.Single:
						return typeof(float);
					case TypeCode.Double:
						return typeof(double);
					case TypeCode.Decimal:
						return typeof(decimal);
					case TypeCode.DateTime:
						return typeof(DateTime);
					case TypeCode.String:
						return typeof(string);
					}
					return typeof(string);
				}
				if (this.a == null)
				{
					return typeof(object);
				}
				return this.a;
			}
			set
			{
				if (this.TypeCode != TypeCode.Object)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒽᓢᓙᓎᒬᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓝᓘᒉᒽᓢᓙᓎᒬᓘᓍᓎᒗᒸᓋᓓᓎᓌᓝᒉᓒᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢ"));
				}
				if (this.a == null || this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0002721F File Offset: 0x0002541F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetType()
		{
			if (this.TypeCode == TypeCode.Object)
			{
				this.a = null;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00027231 File Offset: 0x00025431
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeType()
		{
			return this.TypeCode == TypeCode.Object && this.a != null;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0002724A File Offset: 0x0002544A
		[Browsable(false)]
		public TimeLine TimeLine
		{
			get
			{
				if (base.BaseTable != null)
				{
					return ((JNSK)base.BaseTable).a();
				}
				return null;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00027266 File Offset: 0x00025466
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0002726E File Offset: 0x0002546E
		[Description("Indicates whether the field should have a ValueList.")]
		[DefaultValue(false)]
		public bool HasValueList
		{
			get
			{
				return base.BaseHasValueList;
			}
			set
			{
				base.BaseHasValueList = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00027277 File Offset: 0x00025477
		[DefaultValue(null)]
		[Description("The TimeLineValueListItemCollection associated with the field.")]
		[Browsable(false)]
		public TimeLineValueListItemCollection ValueList
		{
			get
			{
				return (TimeLineValueListItemCollection)base.BaseValueList;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00027284 File Offset: 0x00025484
		protected override JanusValueItemCollectionBase CreateValueList()
		{
			return new TimeLineValueListItemCollection(this);
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0002728C File Offset: 0x0002548C
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x00027294 File Offset: 0x00025494
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.TimeLine.Design.ImageIndexConverter))]
		public int ImageIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000272BC File Offset: 0x000254BC
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x000272C4 File Offset: 0x000254C4
		[DefaultValue("")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.TimeLine.Design.ImageKeyConverter))]
		public string ImageKey
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.a = -1;
					this.b();
				}
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000272F8 File Offset: 0x000254F8
		internal int a(TimeLineItem A_1)
		{
			int result;
			try
			{
				if (this.b)
				{
					if (this.HasValueList)
					{
						object value = A_1.GetValue(this);
						TimeLineValueListItem timeLineValueListItem = this.ValueList[value];
						if (timeLineValueListItem != null)
						{
							if (timeLineValueListItem.Image != null)
							{
								return timeLineValueListItem.Image.Width;
							}
							ImageList imageList = this.TimeLine.al();
							if (imageList != null)
							{
								if (timeLineValueListItem.ImageKey.Length > 0 && imageList.Images.ContainsKey(timeLineValueListItem.ImageKey))
								{
									return imageList.ImageSize.Width;
								}
								if (timeLineValueListItem.ImageIndex >= 0 && timeLineValueListItem.ImageIndex < imageList.Images.Count)
								{
									return imageList.ImageSize.Width;
								}
							}
						}
					}
					ImageList imageList2 = this.TimeLine.al();
					if (imageList2 != null)
					{
						if (this.b.Length > 0 && imageList2.Images.ContainsKey(this.b))
						{
							return imageList2.ImageSize.Width;
						}
						if (this.a >= 0 && this.a < imageList2.Images.Count)
						{
							return imageList2.ImageSize.Width;
						}
					}
				}
				result = 0;
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00027460 File Offset: 0x00025660
		internal Image a(TimeLineItem A_1)
		{
			Image result;
			try
			{
				if (this.b)
				{
					if (this.HasValueList)
					{
						object value = A_1.GetValue(this);
						TimeLineValueListItem timeLineValueListItem = this.ValueList[value];
						if (timeLineValueListItem != null)
						{
							if (timeLineValueListItem.Image != null)
							{
								return timeLineValueListItem.Image;
							}
							ImageList imageList = this.TimeLine.al();
							if (imageList != null)
							{
								if (timeLineValueListItem.ImageKey.Length > 0 && imageList.Images.ContainsKey(timeLineValueListItem.ImageKey))
								{
									return imageList.Images[timeLineValueListItem.ImageKey];
								}
								if (timeLineValueListItem.ImageIndex >= 0 && timeLineValueListItem.ImageIndex < imageList.Images.Count)
								{
									return imageList.Images[timeLineValueListItem.ImageIndex];
								}
							}
						}
					}
					ImageList imageList2 = this.TimeLine.al();
					if (imageList2 != null)
					{
						if (this.b.Length > 0 && imageList2.Images.ContainsKey(this.b))
						{
							return imageList2.Images[this.b];
						}
						if (this.a >= 0 && this.a < imageList2.Images.Count)
						{
							return imageList2.Images[this.a];
						}
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x000275D0 File Offset: 0x000257D0
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x000275D8 File Offset: 0x000257D8
		[DefaultValue(false)]
		[Description("Indicates whether the image from this field will be used as the image of the item when the item has no image defined.")]
		public bool ItemsImage
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.TimeLine != null)
					{
						if (value)
						{
							this.TimeLine.a(this);
							return;
						}
						this.TimeLine.a(null);
					}
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0002760E File Offset: 0x0002580E
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00027616 File Offset: 0x00025816
		[DefaultValue("")]
		[Description("Represents the key used to identify this object in a colletion.")]
		public string Key
		{
			get
			{
				return base.BaseKey;
			}
			set
			{
				base.BaseKey = value;
				if (string.IsNullOrEmpty(this.DataMember) && this.a == DataMemberMapping.Custom)
				{
					base.BaseDataMember = value;
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0002763C File Offset: 0x0002583C
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00027644 File Offset: 0x00025844
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IComparer GroupComparer
		{
			get
			{
				return base.BaseGroupComparer;
			}
			set
			{
				base.BaseGroupComparer = value;
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002764D File Offset: 0x0002584D
		protected override void Initialize(PropertyDescriptor propertyDescriptor)
		{
			base.Initialize(propertyDescriptor);
			if (propertyDescriptor != null)
			{
				this.TypeCode = base.BaseDataTypeCode;
			}
		}

		// Token: 0x0400025C RID: 604
		private string a;

		// Token: 0x0400025D RID: 605
		private bool a;

		// Token: 0x0400025E RID: 606
		private DataMemberMapping a = DataMemberMapping.Custom;

		// Token: 0x0400025F RID: 607
		private TypeCode a = TypeCode.String;

		// Token: 0x04000260 RID: 608
		private Type a;

		// Token: 0x04000261 RID: 609
		private int a = -1;

		// Token: 0x04000262 RID: 610
		private string b = global::a.a("");

		// Token: 0x04000263 RID: 611
		private bool b;
	}
}
