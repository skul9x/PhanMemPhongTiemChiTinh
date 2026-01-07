using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000036 RID: 54
	[TypeConverter(typeof(ScheduleFieldConverter))]
	public class ScheduleField : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00043E76 File Offset: 0x00042076
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00043E7E File Offset: 0x0004207E
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00043E81 File Offset: 0x00042081
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00043E84 File Offset: 0x00042084
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.a = (DataMemberMapping)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒶᓊᓙᓙᓒᓗᓐ"), typeof(DataMemberMapping), DataMemberMapping.Custom);
			this.a = (TypeCode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒬᓘᓍᓎ"), typeof(TypeCode), TypeCode.String);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓌᓕᓞᓍᓎᒲᓗᒬᓘᓙᓢ"), typeof(bool), false);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
			if (text != null && this.TypeCode == TypeCode.Object)
			{
				try
				{
					this.Type = Type.GetType(text);
					return;
				}
				catch
				{
					this.a = null;
					return;
				}
			}
			this.a = null;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00043FC4 File Offset: 0x000421C4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.a);
			}
			if (this.a != DataMemberMapping.Custom)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒶᓊᓙᓙᓒᓗᓐ"), this.a);
			}
			if (this.b != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (this.TypeCode != TypeCode.String)
			{
				info.AddValue(global::a.a("ᒽᓢᓙᓎᒬᓘᓍᓎ"), this.a);
			}
			if (this.TypeCode == TypeCode.Object && this.Type != typeof(object))
			{
				info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"), this.Type.FullName);
			}
			if (this.b)
			{
				info.AddValue(global::a.a("ᒲᓗᓌᓕᓞᓍᓎᒲᓗᒬᓘᓙᓢ"), this.b);
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000440C4 File Offset: 0x000422C4
		public ScheduleField()
		{
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00044114 File Offset: 0x00042314
		public ScheduleField(string dataMember)
		{
			this.a = dataMember;
			this.b = dataMember;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00044174 File Offset: 0x00042374
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x000441F8 File Offset: 0x000423F8
		[Description("Indicates the name of a property in the data source from which the field gets its data.")]
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string DataMember
		{
			get
			{
				if (this.a != DataMemberMapping.Custom && this.Schedule != null)
				{
					switch (this.a)
					{
					case DataMemberMapping.StartTimeMember:
						return this.Schedule.U();
					case DataMemberMapping.EndTimeMember:
						return this.Schedule.V();
					case DataMemberMapping.TextMember:
						return this.Schedule.W();
					case DataMemberMapping.OwnerMember:
						return this.Schedule.Y();
					case DataMemberMapping.DescriptionMember:
						return this.Schedule.X();
					}
				}
				return this.a;
			}
			set
			{
				if (this.a != DataMemberMapping.Custom)
				{
					this.a = DataMemberMapping.Custom;
					this.a = value;
					if (this.Schedule != null)
					{
						if (this.Schedule.FilterConditionApplied != null && this.Schedule.FilterConditionApplied.a(this))
						{
							this.Schedule.af();
						}
						this.Schedule.@as();
						return;
					}
				}
				else if (this.a != value)
				{
					if (this.b == this.a)
					{
						this.b = global::a.a("");
					}
					if (this.Schedule != null)
					{
						if (this.Schedule.FilterConditionApplied != null && this.Schedule.FilterConditionApplied.a(this))
						{
							this.Schedule.af();
						}
						this.Schedule.@as();
					}
					this.a = value;
					if (this.b == global::a.a(""))
					{
						this.b = this.a;
					}
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x000442FA File Offset: 0x000424FA
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00044304 File Offset: 0x00042504
		[Description("Indicates whether the casing should be ignored when comparing text.")]
		[DefaultValue(true)]
		public bool CompareIgnoreCase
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
					if (this.Schedule != null)
					{
						if (this.Schedule.FilterConditionApplied != null && this.Schedule.FilterConditionApplied.a(this))
						{
							this.Schedule.af();
						}
						this.Schedule.@as();
					}
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0004435F File Offset: 0x0004255F
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00044368 File Offset: 0x00042568
		[Description("Specifies to which property of a ScheduleAppointment the field is bound to.")]
		[DefaultValue(DataMemberMapping.Custom)]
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
					if (this.Schedule != null)
					{
						if (this.Schedule.FilterConditionApplied != null && this.Schedule.FilterConditionApplied.Field.Equals(this))
						{
							this.Schedule.af();
						}
						this.Schedule.@as();
					}
				}
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000443C8 File Offset: 0x000425C8
		internal PropertyDescriptor a()
		{
			try
			{
				if (this.Schedule != null)
				{
					return this.Schedule.P().GetItemProperties().Find(this.a, true);
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00044418 File Offset: 0x00042618
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00044420 File Offset: 0x00042620
		private void a()
		{
			if (this.a != null)
			{
				this.a.a(this, FieldEditType.Change);
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00044437 File Offset: 0x00042637
		private void b()
		{
			if (this.a != null)
			{
				this.a.Schedule.Invalidate();
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00044451 File Offset: 0x00042651
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x0004448A File Offset: 0x0004268A
		[DefaultValue(TypeCode.String)]
		[Description("Represents the TypeCode of the values in the field.")]
		public TypeCode TypeCode
		{
			get
			{
				if (this.a != null && !this.a.Schedule.T())
				{
					this.a = this.a.Schedule.a(this);
				}
				return this.a;
			}
			set
			{
				if (this.a != null && !this.a.Schedule.T())
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓖᓘᓍᓎ"));
				}
				this.a = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x000444C0 File Offset: 0x000426C0
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0004460A File Offset: 0x0004280A
		[Browsable(false)]
		public Type Type
		{
			get
			{
				if (this.TypeCode != TypeCode.Object)
				{
					switch (this.a)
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
				if (this.a != TypeCode.Object)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒽᓢᓙᓎᒬᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓝᓘᒉᒽᓢᓙᓎᒬᓘᓍᓎᒗᒸᓋᓓᓎᓌᓝᒉᓒᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢ"));
				}
				if (this.a == null || this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0004463D File Offset: 0x0004283D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetType()
		{
			if (this.a == TypeCode.Object)
			{
				this.a = null;
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0004464F File Offset: 0x0004284F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeType()
		{
			return this.a == TypeCode.Object && this.a != null;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00044668 File Offset: 0x00042868
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Schedule;
				}
				return null;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0004467F File Offset: 0x0004287F
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00044687 File Offset: 0x00042887
		[Description("Represents the key used to identify this object in a colletion.")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00044690 File Offset: 0x00042890
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x00044698 File Offset: 0x00042898
		[Description("Indicates whether the value of the field is also copied when the user is copying an appointment.")]
		[DefaultValue(false)]
		public bool IncludeInCopy
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x0400038A RID: 906
		private string a = global::a.a("");

		// Token: 0x0400038B RID: 907
		private bool a = true;

		// Token: 0x0400038C RID: 908
		private DataMemberMapping a = DataMemberMapping.Custom;

		// Token: 0x0400038D RID: 909
		internal int a = -1;

		// Token: 0x0400038E RID: 910
		internal ScheduleFieldCollection a;

		// Token: 0x0400038F RID: 911
		private TypeCode a = TypeCode.String;

		// Token: 0x04000390 RID: 912
		private Type a;

		// Token: 0x04000391 RID: 913
		private string b = global::a.a("");

		// Token: 0x04000392 RID: 914
		private bool b;
	}
}
