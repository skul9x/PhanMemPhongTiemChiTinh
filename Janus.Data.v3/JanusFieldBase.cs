using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x02000027 RID: 39
	public class JanusFieldBase : JanusCollectionElement, IJanusField, IValueConverter
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0000EAA6 File Offset: 0x0000DAA6
		public JanusFieldBase()
		{
			this.SetDefaultFieldValues();
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000EAB4 File Offset: 0x0000DAB4
		public JanusFieldBase(string dataMember)
		{
			this.SetDefaultFieldValues();
			this.Initialize(dataMember);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000EACC File Offset: 0x0000DACC
		protected virtual void SetDefaultFieldValues()
		{
			this.a = false;
			this.g = string.Empty;
			this.f = string.Empty;
			this.i = string.Empty;
			this.h = string.Empty;
			this.a = CompareTarget.Value;
			this.b = true;
			this.c = false;
			this.a = GroupInterval.Value;
			this.b = FormatMode.UseIFormattable;
			this.c = global::a.a("");
			this.d = global::a.a("");
			this.e = global::a.a("");
			this.b = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			this.a = FormatMode.UseDefault;
			this.a = null;
			this.a = TypeCode.Object;
			this.a = FilterEditType.Default;
			this.a = ColumnBoundMode.Bound;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000EB92 File Offset: 0x0000DB92
		protected virtual JanusValueItemCollectionBase CreateValueList()
		{
			return JanusValueItemCollectionBase.a(this);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000EB9A File Offset: 0x0000DB9A
		protected virtual void Initialize(string dataMember)
		{
			this.g = dataMember;
			this.f = dataMember;
			this.i = Regex.Replace(dataMember, global::a.a("ᒑᓅᓙᓤᒵᓕᓦᒒᒑᓅᓙᓤᒵᓞᓦᒒᓥᓈᒔ"), global::a.a("ᒍᒚᒉᒍᒛ"));
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000EBCC File Offset: 0x0000DBCC
		protected virtual void Initialize(PropertyDescriptor propertyDescriptor)
		{
			if (propertyDescriptor != null)
			{
				this.g = propertyDescriptor.Name;
				TypeCode dataTypeCode = this.GetDataTypeCode(propertyDescriptor.PropertyType);
				if (dataTypeCode == TypeCode.DateTime)
				{
					this.a = GroupInterval.Date;
					this.c = global::a.a("ᓍ");
				}
				else if (dataTypeCode == TypeCode.Decimal)
				{
					this.c = global::a.a("ᓌ");
				}
				this.a = dataTypeCode;
				this.i = Regex.Replace(propertyDescriptor.DisplayName, global::a.a("ᒑᓅᓙᓤᒵᓕᓦᒒᒑᓅᓙᓤᒵᓞᓦᒒᓥᓈᒔ"), global::a.a("ᒍᒚᒉᒍᒛ"));
			}
			else
			{
				this.g = global::a.a("");
			}
			this.f = this.g;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000EC74 File Offset: 0x0000DC74
		protected TypeCode GetDataTypeCode(Type type)
		{
			if (type == null)
			{
				return TypeCode.Object;
			}
			if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Nullable<>))
			{
				return Type.GetTypeCode(type);
			}
			Type[] genericArguments = type.GetGenericArguments();
			if (genericArguments.Length != 1)
			{
				return TypeCode.Object;
			}
			Type type2 = genericArguments[0];
			if (type2 == null)
			{
				return TypeCode.Object;
			}
			return Type.GetTypeCode(type2);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000ECC8 File Offset: 0x0000DCC8
		private new DataSourceManager a()
		{
			IJanusTable baseTable = this.BaseTable;
			if (baseTable != null)
			{
				return baseTable.DataSourceManager;
			}
			return null;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000ECE7 File Offset: 0x0000DCE7
		private new JNSK a()
		{
			if (this.a == null)
			{
				this.a = new JNSK(this.a());
				this.a.a(this.e);
			}
			return this.a;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000ED19 File Offset: 0x0000DD19
		private new void a()
		{
			this.a = null;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000ED24 File Offset: 0x0000DD24
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000ED85 File Offset: 0x0000DD85
		protected TypeCode BaseDataTypeCode
		{
			get
			{
				if (this.c)
				{
					IJanusTable janusTable = this.a();
					if (janusTable != null && janusTable.Fields.Count > 0)
					{
						return janusTable.Fields[0].DataTypeCode;
					}
				}
				PropertyDescriptor basePropertyDescriptor = this.BasePropertyDescriptor;
				if (basePropertyDescriptor != null)
				{
					return this.GetDataTypeCode(this.a.PropertyType);
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000ED8E File Offset: 0x0000DD8E
		protected virtual FilterEditType BaseDefaultFilterEditType
		{
			get
			{
				if (this.BaseDataTypeCode == TypeCode.DateTime && this.a == CompareTarget.Value)
				{
					return FilterEditType.CalendarCombo;
				}
				if (this.BaseDataTypeCode == TypeCode.String || this.a == CompareTarget.Text)
				{
					return FilterEditType.ComboBox;
				}
				if (this.BaseHasValueList)
				{
					return FilterEditType.ComboBox;
				}
				return FilterEditType.EditBox;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000EDC4 File Offset: 0x0000DDC4
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000EDCC File Offset: 0x0000DDCC
		protected virtual FilterEditType BaseFilterEditType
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000EDD5 File Offset: 0x0000DDD5
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000EDDD File Offset: 0x0000DDDD
		protected IComparer BaseGroupComparer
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000EDE8 File Offset: 0x0000DDE8
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000EE26 File Offset: 0x0000DE26
		protected ColumnBoundMode BaseBoundMode
		{
			get
			{
				IJanusTable baseTable = this.BaseTable;
				if (baseTable != null && baseTable.DataSourceManager != null && baseTable.DataSourceManager.BoundMode == BoundMode.Unbound && this.a != ColumnBoundMode.UnboundFetch)
				{
					return ColumnBoundMode.UnboundKeepValues;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ColumnBoundMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000EE4C File Offset: 0x0000DE4C
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0000EE63 File Offset: 0x0000DE63
		protected FormatMode BaseGroupFormatMode
		{
			get
			{
				if (this.a == FormatMode.UseDefault)
				{
					return this.b;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000EE6C File Offset: 0x0000DE6C
		protected bool BaseShouldSerializeGroupFormatMode()
		{
			return this.a != FormatMode.UseDefault;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000EE7A File Offset: 0x0000DE7A
		protected void BaseResetGroupFormatMode()
		{
			this.a = FormatMode.UseDefault;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000EE83 File Offset: 0x0000DE83
		protected bool BaseShouldSerializeGroupFormatString()
		{
			return this.a != null;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000EE91 File Offset: 0x0000DE91
		protected void BaseResetGroupFormatString()
		{
			this.a = null;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000EE9A File Offset: 0x0000DE9A
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0000EEB1 File Offset: 0x0000DEB1
		protected string BaseGroupFormatString
		{
			get
			{
				if (this.a == null)
				{
					return this.c;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000EEBA File Offset: 0x0000DEBA
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0000EEC2 File Offset: 0x0000DEC2
		protected FormatMode BaseFormatMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FormatMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == FormatMode.UseDefault)
				{
					value = FormatMode.UseIFormattable;
				}
				this.b = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000EEEE File Offset: 0x0000DEEE
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000EEF6 File Offset: 0x0000DEF6
		protected string BaseGroupEmptyString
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000EEFF File Offset: 0x0000DEFF
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0000EF07 File Offset: 0x0000DF07
		protected string BaseMask
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e == null)
				{
					this.e = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					this.a();
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000EF3C File Offset: 0x0000DF3C
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0000EF44 File Offset: 0x0000DF44
		protected string BaseFormatString
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				this.c = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000EF5C File Offset: 0x0000DF5C
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000EF64 File Offset: 0x0000DF64
		protected string BaseNullText
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				this.d = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000EF7C File Offset: 0x0000DF7C
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000EF84 File Offset: 0x0000DF84
		protected IComparer BaseSortComparer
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000EF8D File Offset: 0x0000DF8D
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0000EF95 File Offset: 0x0000DF95
		protected bool BaseHasValueList
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (this.d)
					{
						this.a = null;
					}
					this.d = value;
					if (this.d)
					{
						this.a = this.CreateValueList();
					}
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000EFCA File Offset: 0x0000DFCA
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0000EFD2 File Offset: 0x0000DFD2
		protected GroupInterval BaseGroupInterval
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupInterval), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == GroupInterval.Default)
				{
					value = GroupInterval.Value;
				}
				this.a = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000EFFE File Offset: 0x0000DFFE
		protected JanusValueItemCollectionBase BaseValueList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000F006 File Offset: 0x0000E006
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0000F00E File Offset: 0x0000E00E
		protected string BaseDataMember
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (this.f != value)
				{
					this.f = value;
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000F02F File Offset: 0x0000E02F
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000F037 File Offset: 0x0000E037
		protected string BaseDisplayName
		{
			get
			{
				return this.i;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (this.i != value)
				{
					this.i = value;
					this.OnDisplayNameChanged();
				}
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000F05E File Offset: 0x0000E05E
		protected virtual void OnDisplayNameChanged()
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000F060 File Offset: 0x0000E060
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0000F068 File Offset: 0x0000E068
		protected string BaseKey
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000F071 File Offset: 0x0000E071
		protected PropertyDescriptor BasePropertyDescriptor
		{
			get
			{
				if (this.BaseBoundMode == ColumnBoundMode.Bound && this.a == null && this.BaseTable != null)
				{
					this.a = this.BaseTable.a(this.f);
				}
				return this.a;
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000F0A8 File Offset: 0x0000E0A8
		protected virtual object GetUnboundValue(JanusRow row)
		{
			return null;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000F0AC File Offset: 0x0000E0AC
		protected Image BaseGetImageValue(JanusRow row)
		{
			object obj = this.BaseGetValue(row);
			byte[] array = obj as byte[];
			Image image = null;
			if (array != null)
			{
				MemoryStream memoryStream = new MemoryStream(array, 0, array.Length, true, true);
				try
				{
					image = Image.FromStream(memoryStream);
				}
				catch
				{
					image = null;
				}
				memoryStream.Close();
				memoryStream = null;
			}
			if (image == null)
			{
				image = (obj as Image);
			}
			return image;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000F10C File Offset: 0x0000E10C
		protected object BaseGetMultipleValuesList(JanusRow row)
		{
			IList list = row.GetValue(this) as IList;
			IJanusTable janusTable = this.a();
			if (list != null && janusTable != null)
			{
				ArrayList arrayList = new ArrayList(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					arrayList.Add(((JanusFieldBase)janusTable.Fields[0]).a(list[i]));
				}
				try
				{
					arrayList.Sort();
				}
				catch
				{
				}
				object[] array = new object[arrayList.Count];
				for (int j = 0; j < arrayList.Count; j++)
				{
					array[j] = arrayList[j];
				}
				return array;
			}
			return new object[0];
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000F1CC File Offset: 0x0000E1CC
		protected object BaseGetValue(JanusRow row)
		{
			if (row != null)
			{
				if (this.a)
				{
					return row.DataRow;
				}
				switch (this.BaseBoundMode)
				{
				case ColumnBoundMode.Bound:
					if (!this.c)
					{
						return row.a(this, this.f);
					}
					return this.BaseGetMultipleValuesList(row);
				case ColumnBoundMode.UnboundFetch:
					return this.GetUnboundValue(row);
				case ColumnBoundMode.UnboundKeepValues:
					if (this.BaseTable.a() && this.BaseTable.a().BaseBoundMode == ColumnBoundMode.UnboundKeepValues)
					{
						return row.DataRow;
					}
					return row.a(this, this.f);
				}
			}
			return null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000F268 File Offset: 0x0000E268
		protected void BaseSetImageValue(JanusRow row, object value)
		{
			if (this.BasePropertyDescriptor != null)
			{
				Image image = value as Image;
				if (image != null && this.BasePropertyDescriptor.PropertyType == typeof(byte[]))
				{
					MemoryStream memoryStream = new MemoryStream();
					image.Save(memoryStream, ImageFormat.Bmp);
					memoryStream.Flush();
					memoryStream.Position = 0L;
					byte[] buffer = new byte[memoryStream.Length];
					memoryStream.Read(buffer, 0, (int)memoryStream.Length);
					memoryStream.Close();
					this.BaseSetValue(row, memoryStream.ToArray());
					return;
				}
			}
			this.BaseSetValue(row, value);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000F2F7 File Offset: 0x0000E2F7
		internal void a(JanusRow A_1, object A_2)
		{
			this.e = true;
			this.b(A_1, A_2);
			this.e = false;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000F310 File Offset: 0x0000E310
		private void b(JanusRow A_1, object A_2)
		{
			object obj = A_1.a(this, this.f);
			IList list;
			if (A_2 == null)
			{
				list = new ArrayList();
			}
			else
			{
				list = (A_2 as IList);
			}
			if (list == null)
			{
				throw new InvalidOperationException(global::a.a("ᒿᓊᓕᓞᓎᒉᓒᓗᒉᓌᓘᓕᓞᓖᓗᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓕᓒᓜᓝ"));
			}
			IList list2;
			if (obj is BindableList)
			{
				list2 = ((BindableList)obj).List;
			}
			else
			{
				list2 = (obj as IList);
			}
			if (list2 != null && list != null)
			{
				if (A_1 is JanusNewDataRow && !this.e)
				{
					((JanusNewDataRow)A_1).a(this, A_2);
					return;
				}
				bool[] array = new bool[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					array[i] = false;
				}
				JanusFieldBase janusFieldBase = (JanusFieldBase)this.a().Fields[0];
				for (int j = list2.Count - 1; j >= 0; j--)
				{
					object a_ = list2[j];
					object value = janusFieldBase.a(a_);
					int num = list.IndexOf(value);
					if (num == -1)
					{
						list2.RemoveAt(j);
					}
					else
					{
						array[num] = true;
					}
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (!array[k])
					{
						object obj2 = this.CreateMultipleValueItem(list[k]);
						if (obj2 == null && list2.GetType() == typeof(List<JanusRowCache>))
						{
							obj2 = new JanusRowCache();
							((JanusRowCache)obj2).a = new object[]
							{
								list[k]
							};
						}
						if (obj2 != null)
						{
							list2.Add(obj2);
						}
						else
						{
							IBindingList bindingList = list2 as IBindingList;
							if (bindingList != null)
							{
								obj2 = bindingList.AddNew();
								JNSA.a(JNSA.a(this.a()), obj2, janusFieldBase.BasePropertyDescriptor, janusFieldBase.BaseDataMember, list[k]);
								IEditableObject editableObject = obj2 as IEditableObject;
								if (editableObject != null)
								{
									editableObject.EndEdit();
								}
							}
							else
							{
								list2.Add(list[k]);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000F502 File Offset: 0x0000E502
		protected virtual object CreateMultipleValueItem(object value)
		{
			return null;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000F508 File Offset: 0x0000E508
		protected void BaseSetValue(JanusRow row, object value)
		{
			if (this.c && this.BaseBoundMode == ColumnBoundMode.Bound)
			{
				this.b(row, value);
				return;
			}
			if (this.BaseBoundMode == ColumnBoundMode.UnboundKeepValues && value != null && value != DBNull.Value && this.a != TypeCode.Object)
			{
				value = Convert.ChangeType(value, this.a);
			}
			row.SetValue(this, value);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000F564 File Offset: 0x0000E564
		internal object a(object A_1)
		{
			if (this.a)
			{
				return A_1;
			}
			JanusRowCache janusRowCache = A_1 as JanusRowCache;
			if (janusRowCache != null)
			{
				return janusRowCache.a(this.Index);
			}
			return JNSA.a(A_1, null, this.f);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000F5A0 File Offset: 0x0000E5A0
		protected virtual object BaseGetValueToCompare(JanusRow row)
		{
			object dataRow = row.DataRow;
			if (dataRow == null)
			{
				return DBNull.Value;
			}
			if (this.a != CompareTarget.Value)
			{
				if (this.c)
				{
					Array array = this.BaseGetValue(row) as Array;
					if (array != null)
					{
						string[] array2 = new string[array.Length];
						for (int i = 0; i < array2.Length; i++)
						{
							array2[i] = this.FormatValue(array.GetValue(i));
						}
						return array2;
					}
				}
				return this.BaseGetText(row);
			}
			object obj = this.BaseGetValue(row);
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000F629 File Offset: 0x0000E629
		protected JanusTableBase BaseTable
		{
			get
			{
				if (base.CollectionOwner == null)
				{
					return null;
				}
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000F640 File Offset: 0x0000E640
		string IValueConverter.FormatValue(object value)
		{
			return this.FormatValue(value);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000F649 File Offset: 0x0000E649
		protected virtual string BaseGetText(JanusRow row)
		{
			if (this.BaseTable.a())
			{
				return this.BaseTable.a().FormatValue(this.BaseGetValue(row));
			}
			return this.FormatValue(this.BaseGetValue(row));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000F67D File Offset: 0x0000E67D
		internal string a(object A_1)
		{
			return this.FormatValue(A_1, this.b, this.c, this.d);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000F698 File Offset: 0x0000E698
		internal string a(object A_1, FormatMode A_2, string A_3, string A_4)
		{
			return this.FormatValue(A_1, A_2, A_3, A_4);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000F6A8 File Offset: 0x0000E6A8
		protected string FormatValue(object value)
		{
			if (!this.c)
			{
				return this.FormatValue(value, this.b, this.c, this.d);
			}
			Array array = value as Array;
			if (array != null)
			{
				string text = global::a.a("");
				for (int i = 0; i < array.Length; i++)
				{
					text += this.FormatValue(array.GetValue(i), this.b, this.c, this.d);
					if (i < array.Length - 1)
					{
						text += global::a.a("ᒕᒉ");
					}
				}
				return text;
			}
			return this.FormatValue(value, this.b, this.c, this.d);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000F760 File Offset: 0x0000E760
		protected virtual string FormatValue(object value, FormatMode formatMode, string formatString, string nullText)
		{
			if (this.d && this.a != null)
			{
				IJanusValueItemCollection janusValueItemCollection = this.a;
				if (janusValueItemCollection.ReplaceValues)
				{
					IJanusValueItem janusValueItem = janusValueItemCollection[value];
					if (janusValueItem != null)
					{
						return janusValueItem.Text;
					}
				}
			}
			if (value == null || value == DBNull.Value)
			{
				return nullText;
			}
			if (formatMode == FormatMode.UseInputMask)
			{
				return this.a().a(value);
			}
			if (formatMode == FormatMode.UseStringFormat)
			{
				if (formatString.Length > 0)
				{
					return string.Format(formatString, value);
				}
			}
			else if (formatString.Length > 0)
			{
				IFormattable formattable = value as IFormattable;
				if (formattable != null)
				{
					try
					{
						return formattable.ToString(formatString, this.a().CurrentCulture);
					}
					catch
					{
					}
				}
			}
			return value.ToString();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000F818 File Offset: 0x0000E818
		object IValueConverter.ParseText(string text)
		{
			return this.ParseText(text);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000F821 File Offset: 0x0000E821
		protected virtual object ParseText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return text;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000F82E File Offset: 0x0000E82E
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000F836 File Offset: 0x0000E836
		protected bool BaseCompareIgnoreCase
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
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000F848 File Offset: 0x0000E848
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0000F850 File Offset: 0x0000E850
		protected CompareTarget BaseCompareTarget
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
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0000F862 File Offset: 0x0000E862
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0000F86A File Offset: 0x0000E86A
		protected bool BaseMultipleValues
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (this.a != null)
					{
						this.a = null;
					}
				}
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000F88B File Offset: 0x0000E88B
		private void b()
		{
			if (this.c && this.a == null)
			{
				this.a = new JanusTableBase(this);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0000F8A9 File Offset: 0x0000E8A9
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0000F8B1 File Offset: 0x0000E8B1
		protected string BaseMultipleValuesDataMember
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					if (this.a != null)
					{
						this.a = null;
					}
				}
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000F8D7 File Offset: 0x0000E8D7
		internal new IJanusTable a()
		{
			this.b();
			return this.a;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000F8E5 File Offset: 0x0000E8E5
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x0000F8ED File Offset: 0x0000E8ED
		protected JanusCustomGroupBase BaseCustomGroup
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null)
				{
					if (value.a().a() != base.CollectionOwner)
					{
						throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᓜᒉᓝᓑᓊᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓝᓊᓋᓕᓎᒉᓌᓊᓗᒉᓋᓎᒉᓞᓜᓎᓍᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000F91C File Offset: 0x0000E91C
		internal void a(PropertyDescriptor A_1)
		{
			this.Initialize(A_1);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000F925 File Offset: 0x0000E925
		internal void a(DataTable A_1)
		{
			if (A_1 != null && this.BaseBoundMode == ColumnBoundMode.Bound && A_1.Columns.Contains(this.f))
			{
				this.InitializeDataColumnProperties(A_1.Columns[this.f]);
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000F95C File Offset: 0x0000E95C
		protected virtual void InitializeDataColumnProperties(DataColumn column)
		{
			if (column != null && !string.IsNullOrEmpty(column.Caption))
			{
				this.i = Regex.Replace(column.Caption, global::a.a("ᒑᓅᓙᓤᒵᓕᓦᒒᒑᓅᓙᓤᒵᓞᓦᒒᓥᓈᒔ"), global::a.a("ᒍᒚᒉᒍᒛ"));
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000F993 File Offset: 0x0000E993
		internal object a(JanusRow A_1)
		{
			return this.BaseGetValue(A_1);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000F99C File Offset: 0x0000E99C
		internal string a(JanusRow A_1)
		{
			return this.BaseGetText(A_1);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000F9A5 File Offset: 0x0000E9A5
		internal object b(JanusRow A_1)
		{
			return this.BaseGetValueToCompare(A_1);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000F9B0 File Offset: 0x0000E9B0
		private int a(object A_1, object A_2)
		{
			IList list = A_1 as IList;
			IList list2 = A_2 as IList;
			if (list != null)
			{
				if (list2 == null)
				{
					return 1;
				}
				CultureInfo a_ = JNSA.a(this.a());
				for (int i = 0; i < list.Count; i++)
				{
					if (i >= list2.Count)
					{
						return 1;
					}
					int num = JNSA.a(a_, list[i], list2[i], this.a, this.b, false);
					if (num != 0)
					{
						return num;
					}
				}
				if (list2.Count == list.Count)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (list2 != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000FA3D File Offset: 0x0000EA3D
		protected virtual Image BaseGetDisplayImage()
		{
			return null;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000FA40 File Offset: 0x0000EA40
		protected virtual JanusValueItemCollectionBase BaseGetFilterValueList()
		{
			if (!this.d)
			{
				if (this.BaseTable != null)
				{
					DataSourceManager dataSourceManager = ((IJanusTable)this.BaseTable).DataSourceManager;
					if (dataSourceManager != null)
					{
						JanusValueItemCollectionBase janusValueItemCollectionBase = this.CreateValueList();
						dataSourceManager.a(this, janusValueItemCollectionBase);
						janusValueItemCollectionBase.a();
						return janusValueItemCollectionBase;
					}
				}
				return null;
			}
			if (this.a == CompareTarget.Text)
			{
				IJanusValueItemCollection janusValueItemCollection = this.CreateValueList();
				foreach (object obj in ((IEnumerable)this.a))
				{
					IJanusValueItem janusValueItem = (IJanusValueItem)obj;
					janusValueItemCollection.Add(janusValueItem.Text, janusValueItem.Text);
				}
				janusValueItemCollection.Sort();
				return janusValueItemCollection as JanusValueItemCollectionBase;
			}
			return this.a;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000FB08 File Offset: 0x0000EB08
		internal int b(object A_1, object A_2)
		{
			if (this.c)
			{
				return this.a(A_1, A_2);
			}
			return JNSA.a(JNSA.a(this.a()), A_1, A_2, this.a, this.b, false);
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000FB3A File Offset: 0x0000EB3A
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0000FB42 File Offset: 0x0000EB42
		bool IJanusField.CompareIgnoreCase
		{
			get
			{
				return this.BaseCompareIgnoreCase;
			}
			set
			{
				this.BaseCompareIgnoreCase = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000FB4B File Offset: 0x0000EB4B
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0000FB53 File Offset: 0x0000EB53
		string IJanusField.DataMember
		{
			get
			{
				return this.BaseDataMember;
			}
			set
			{
				this.BaseDataMember = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000FB5C File Offset: 0x0000EB5C
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x0000FB64 File Offset: 0x0000EB64
		string IJanusField.DisplayName
		{
			get
			{
				return this.BaseDisplayName;
			}
			set
			{
				this.BaseDisplayName = value;
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000FB6D File Offset: 0x0000EB6D
		Image IJanusField.GetDisplayImage()
		{
			return this.BaseGetDisplayImage();
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000FB75 File Offset: 0x0000EB75
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0000FB7D File Offset: 0x0000EB7D
		CompareTarget IJanusField.CompareTarget
		{
			get
			{
				return this.BaseCompareTarget;
			}
			set
			{
				this.BaseCompareTarget = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000FB86 File Offset: 0x0000EB86
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0000FB8E File Offset: 0x0000EB8E
		bool IJanusField.MultipleValues
		{
			get
			{
				return this.BaseMultipleValues;
			}
			set
			{
				this.BaseMultipleValues = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000FB97 File Offset: 0x0000EB97
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0000FB9F File Offset: 0x0000EB9F
		string IJanusField.Key
		{
			get
			{
				return this.BaseKey;
			}
			set
			{
				this.BaseKey = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000FBA8 File Offset: 0x0000EBA8
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0000FBB0 File Offset: 0x0000EBB0
		TypeCode IJanusField.DataTypeCode
		{
			get
			{
				return this.BaseDataTypeCode;
			}
			set
			{
				this.BaseDataTypeCode = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000FBB9 File Offset: 0x0000EBB9
		IJanusTable IJanusField.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000FBC1 File Offset: 0x0000EBC1
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000FBC9 File Offset: 0x0000EBC9
		string IJanusField.MultipleValuesDataMember
		{
			get
			{
				return this.BaseMultipleValuesDataMember;
			}
			set
			{
				this.BaseMultipleValuesDataMember = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000FBD2 File Offset: 0x0000EBD2
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000FBDA File Offset: 0x0000EBDA
		FormatMode IJanusField.FormatMode
		{
			get
			{
				return this.BaseFormatMode;
			}
			set
			{
				this.BaseFormatMode = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000FBE3 File Offset: 0x0000EBE3
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000FBEB File Offset: 0x0000EBEB
		string IJanusField.FormatString
		{
			get
			{
				return this.BaseFormatString;
			}
			set
			{
				this.BaseFormatString = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000FBF4 File Offset: 0x0000EBF4
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000FBFC File Offset: 0x0000EBFC
		string IJanusField.NullText
		{
			get
			{
				return this.BaseNullText;
			}
			set
			{
				this.BaseNullText = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000FC05 File Offset: 0x0000EC05
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000FC0D File Offset: 0x0000EC0D
		string IJanusField.Mask
		{
			get
			{
				return this.BaseMask;
			}
			set
			{
				this.BaseMask = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000FC16 File Offset: 0x0000EC16
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000FC1E File Offset: 0x0000EC1E
		IComparer IJanusField.GroupComparer
		{
			get
			{
				return this.BaseGroupComparer;
			}
			set
			{
				this.BaseGroupComparer = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000FC27 File Offset: 0x0000EC27
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0000FC2F File Offset: 0x0000EC2F
		IJanusCustomGroup IJanusField.CustomGroup
		{
			get
			{
				return this.BaseCustomGroup;
			}
			set
			{
				this.BaseCustomGroup = (JanusCustomGroupBase)value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0000FC3D File Offset: 0x0000EC3D
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0000FC45 File Offset: 0x0000EC45
		ColumnBoundMode IJanusField.BoundMode
		{
			get
			{
				return this.BaseBoundMode;
			}
			set
			{
				this.BaseBoundMode = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000FC4E File Offset: 0x0000EC4E
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0000FC56 File Offset: 0x0000EC56
		string IJanusField.GroupEmptyString
		{
			get
			{
				return this.BaseGroupEmptyString;
			}
			set
			{
				this.BaseGroupEmptyString = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000FC5F File Offset: 0x0000EC5F
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0000FC67 File Offset: 0x0000EC67
		string IJanusField.GroupFormatString
		{
			get
			{
				return this.BaseGroupFormatString;
			}
			set
			{
				this.BaseGroupFormatString = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000FC70 File Offset: 0x0000EC70
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0000FC78 File Offset: 0x0000EC78
		FormatMode IJanusField.GroupFormatMode
		{
			get
			{
				return this.BaseGroupFormatMode;
			}
			set
			{
				this.BaseGroupFormatMode = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000FC81 File Offset: 0x0000EC81
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000FC89 File Offset: 0x0000EC89
		GroupInterval IJanusField.GroupInterval
		{
			get
			{
				return this.BaseGroupInterval;
			}
			set
			{
				this.BaseGroupInterval = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000FC92 File Offset: 0x0000EC92
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000FC9A File Offset: 0x0000EC9A
		IComparer IJanusField.SortComparer
		{
			get
			{
				return this.BaseSortComparer;
			}
			set
			{
				this.BaseSortComparer = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000FCA3 File Offset: 0x0000ECA3
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000FCAB File Offset: 0x0000ECAB
		FilterEditType IJanusField.FilterEditType
		{
			get
			{
				return this.BaseFilterEditType;
			}
			set
			{
				this.BaseFilterEditType = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000FCB4 File Offset: 0x0000ECB4
		FilterEditType IJanusField.DefaultFilterEditType
		{
			get
			{
				return this.BaseDefaultFilterEditType;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000FCBC File Offset: 0x0000ECBC
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0000FCC4 File Offset: 0x0000ECC4
		bool IJanusField.HasValueList
		{
			get
			{
				return this.BaseHasValueList;
			}
			set
			{
				this.BaseHasValueList = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000FCCD File Offset: 0x0000ECCD
		IJanusValueItemCollection IJanusField.ValueList
		{
			get
			{
				return this.BaseValueList;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000FCD5 File Offset: 0x0000ECD5
		IJanusValueItemCollection IJanusField.GetFilterValueList()
		{
			return this.BaseGetFilterValueList();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000FCDD File Offset: 0x0000ECDD
		internal void b(PropertyDescriptor A_1)
		{
			this.a = A_1;
		}

		// Token: 0x040000E1 RID: 225
		internal new bool a;

		// Token: 0x040000E2 RID: 226
		private new FilterEditType a;

		// Token: 0x040000E3 RID: 227
		private new FormatMode a;

		// Token: 0x040000E4 RID: 228
		private new string a;

		// Token: 0x040000E5 RID: 229
		private string b;

		// Token: 0x040000E6 RID: 230
		private new JNSK a;

		// Token: 0x040000E7 RID: 231
		private FormatMode b;

		// Token: 0x040000E8 RID: 232
		private string c;

		// Token: 0x040000E9 RID: 233
		private string d;

		// Token: 0x040000EA RID: 234
		private string e;

		// Token: 0x040000EB RID: 235
		private new IComparer a;

		// Token: 0x040000EC RID: 236
		private new ColumnBoundMode a;

		// Token: 0x040000ED RID: 237
		private new GroupInterval a;

		// Token: 0x040000EE RID: 238
		private string f;

		// Token: 0x040000EF RID: 239
		private string g;

		// Token: 0x040000F0 RID: 240
		private new CompareTarget a;

		// Token: 0x040000F1 RID: 241
		private bool b;

		// Token: 0x040000F2 RID: 242
		private bool c;

		// Token: 0x040000F3 RID: 243
		private new PropertyDescriptor a;

		// Token: 0x040000F4 RID: 244
		private new IJanusTable a;

		// Token: 0x040000F5 RID: 245
		private string h;

		// Token: 0x040000F6 RID: 246
		private string i;

		// Token: 0x040000F7 RID: 247
		private bool d;

		// Token: 0x040000F8 RID: 248
		private new JanusValueItemCollectionBase a;

		// Token: 0x040000F9 RID: 249
		private IComparer b;

		// Token: 0x040000FA RID: 250
		private new JanusCustomGroupBase a;

		// Token: 0x040000FB RID: 251
		private new TypeCode a;

		// Token: 0x040000FC RID: 252
		private bool e;
	}
}
