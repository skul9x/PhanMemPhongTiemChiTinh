using System;
using System.Collections;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013D RID: 317
	[XmlInclude(typeof(ParameterField))]
	[CLSCompliant(true)]
	public class ParameterFields : ArrayList
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x00011ECC File Offset: 0x00010ECC
		public ParameterFields()
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00011EE0 File Offset: 0x00010EE0
		public ParameterFields(ICollection parameterFields) : base(parameterFields)
		{
			if (parameterFields is ParameterFields)
			{
				this.m_Parameters = ((ParameterFields)parameterFields).m_Parameters;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00011F21 File Offset: 0x00010F21
		public ParameterFields(IParameters fields)
		{
			this.m_Parameters = fields;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00011F3C File Offset: 0x00010F3C
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00011F74 File Offset: 0x00010F74
		public override int Capacity
		{
			get
			{
				int result;
				if (this.m_Parameters == null)
				{
					result = base.Capacity;
				}
				else
				{
					result = this.m_Parameters.Count;
				}
				return result;
			}
			set
			{
				if (this.m_Parameters == null)
				{
					base.Capacity = value;
					return;
				}
				throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00011FB0 File Offset: 0x00010FB0
		public override int Count
		{
			get
			{
				int count;
				if (this.m_Parameters == null)
				{
					count = base.Count;
				}
				else
				{
					count = this.m_Parameters.Count;
				}
				return count;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00011FE8 File Offset: 0x00010FE8
		public override bool IsFixedSize
		{
			get
			{
				return this.m_Parameters != null || base.IsFixedSize;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00012018 File Offset: 0x00011018
		public override bool IsReadOnly
		{
			get
			{
				return this.m_Parameters != null || base.IsReadOnly;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00012048 File Offset: 0x00011048
		public override bool IsSynchronized
		{
			get
			{
				bool isSynchronized;
				if (this.m_Parameters == null)
				{
					isSynchronized = base.IsSynchronized;
				}
				else
				{
					isSynchronized = this.m_Parameters.IsSynchronized;
				}
				return isSynchronized;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00012080 File Offset: 0x00011080
		public override object SyncRoot
		{
			get
			{
				object syncRoot;
				if (this.m_Parameters == null)
				{
					syncRoot = base.SyncRoot;
				}
				else
				{
					syncRoot = this.m_Parameters.SyncRoot;
				}
				return syncRoot;
			}
		}

		// Token: 0x170000EE RID: 238
		public ParameterField this[int index]
		{
			get
			{
				ParameterField result;
				if (this.m_Parameters == null)
				{
					object obj = base[index];
					result = (ParameterField)obj;
				}
				else
				{
					result = this.m_Parameters[index];
				}
				return result;
			}
		}

		// Token: 0x170000EF RID: 239
		public ParameterField this[string name]
		{
			get
			{
				ParameterField result;
				if (this.m_Parameters == null)
				{
					result = this[name, null];
				}
				else
				{
					result = this.m_Parameters[name];
				}
				return result;
			}
		}

		// Token: 0x170000F0 RID: 240
		public ParameterField this[string name, string subreportName]
		{
			get
			{
				ParameterField result;
				if (this.m_Parameters == null)
				{
					ParameterField parameterField = this.Find(name, subreportName);
					if (parameterField == null)
					{
						throw new ArgumentOutOfRangeException();
					}
					result = parameterField;
				}
				else
				{
					result = this.m_Parameters[name, subreportName];
				}
				return result;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00012188 File Offset: 0x00011188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object parameterField)
		{
			if (parameterField is ParameterField)
			{
				int result;
				if (this.m_Parameters == null)
				{
					result = base.Add(parameterField);
				}
				else
				{
					result = this.m_Parameters.Add((ParameterField)parameterField);
				}
				return result;
			}
			throw new ArgumentException(SharedSys.GetString("IDS_INVALID_OBJECT_TYPE"));
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000121EC File Offset: 0x000111EC
		public virtual ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType, string reportName)
		{
			ParameterField result;
			if (this.m_Parameters == null)
			{
				ParameterField parameterField = new ParameterField();
				parameterField.ParameterFieldName = name;
				parameterField.ParameterValueType = valueType;
				parameterField.PromptingType = promptingType;
				parameterField.ReportName = reportName;
				base.Add(parameterField);
				result = parameterField;
			}
			else
			{
				result = this.m_Parameters.Add(name, valueType, promptingType, reportName);
			}
			return result;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00012254 File Offset: 0x00011254
		public virtual ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType)
		{
			ParameterField result;
			if (this.m_Parameters == null)
			{
				ParameterField parameterField = new ParameterField();
				parameterField.ParameterFieldName = name;
				parameterField.ParameterValueType = valueType;
				parameterField.PromptingType = promptingType;
				base.Add(parameterField);
				result = parameterField;
			}
			else
			{
				result = this.m_Parameters.Add(name, valueType, promptingType);
			}
			return result;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000122B0 File Offset: 0x000112B0
		public virtual int Add(ParameterField parameterField)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.Add(parameterField);
			}
			else
			{
				result = this.m_Parameters.Add(parameterField);
			}
			return result;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000122EC File Offset: 0x000112EC
		public override void AddRange(ICollection c)
		{
			if (this.m_Parameters == null)
			{
				base.AddRange(c);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00012328 File Offset: 0x00011328
		public override int BinarySearch(int index, int count, object value, IComparer comparer)
		{
			if (this.m_Parameters == null)
			{
				return base.BinarySearch(index, count, value, comparer);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00012368 File Offset: 0x00011368
		public override int BinarySearch(object value, IComparer comparer)
		{
			if (this.m_Parameters == null)
			{
				return base.BinarySearch(value, comparer);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000123A4 File Offset: 0x000113A4
		public override int BinarySearch(object value)
		{
			if (this.m_Parameters == null)
			{
				return base.BinarySearch(value);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000123E0 File Offset: 0x000113E0
		public override void Clear()
		{
			if (this.m_Parameters == null)
			{
				base.Clear();
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001241C File Offset: 0x0001141C
		public override object Clone()
		{
			return new ParameterFields(this);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00012434 File Offset: 0x00011434
		public override bool Contains(object item)
		{
			bool result;
			if (this.m_Parameters == null)
			{
				result = base.Contains(item);
			}
			else
			{
				result = this.m_Parameters.Contains(item);
			}
			return result;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00012470 File Offset: 0x00011470
		public override void CopyTo(int index, Array array, int arrayIndex, int count)
		{
			if (this.m_Parameters == null)
			{
				base.CopyTo(index, array, arrayIndex, count);
			}
			else
			{
				int i = 0;
				int num = index;
				int num2 = arrayIndex;
				while (i < count)
				{
					array.SetValue(this.m_Parameters[num], num2);
					i++;
					num++;
					num2++;
				}
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000124D4 File Offset: 0x000114D4
		public override void CopyTo(Array array, int arrayIndex)
		{
			if (this.m_Parameters == null)
			{
				base.CopyTo(array, arrayIndex);
			}
			else
			{
				this.m_Parameters.CopyTo(array, arrayIndex);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00012510 File Offset: 0x00011510
		public override void CopyTo(Array array)
		{
			if (this.m_Parameters == null)
			{
				base.CopyTo(array);
			}
			else
			{
				this.m_Parameters.CopyTo(array, 0);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001254C File Offset: 0x0001154C
		public override bool Equals(object obj)
		{
			bool result;
			if (this.m_Parameters == null)
			{
				if (obj is ParameterFields)
				{
					ParameterFields parameterFields = (ParameterFields)obj;
					if (this.Count != parameterFields.Count)
					{
						result = false;
					}
					else
					{
						for (int i = 0; i < this.Count; i++)
						{
							if (!object.Equals(this[i], parameterFields[i]))
							{
								return false;
							}
						}
						result = true;
					}
				}
				else
				{
					result = (obj is IParameters && obj.Equals(this));
				}
			}
			else
			{
				result = this.m_Parameters.Equals(obj);
			}
			return result;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00012608 File Offset: 0x00011608
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00012620 File Offset: 0x00011620
		public override IEnumerator GetEnumerator(int index, int count)
		{
			if (this.m_Parameters == null)
			{
				return base.GetEnumerator();
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001265C File Offset: 0x0001165C
		public override IEnumerator GetEnumerator()
		{
			IEnumerator enumerator;
			if (this.m_Parameters == null)
			{
				enumerator = base.GetEnumerator();
			}
			else
			{
				enumerator = this.m_Parameters.GetEnumerator();
			}
			return enumerator;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00012694 File Offset: 0x00011694
		public ParameterField Find(string name, string subreportName)
		{
			ParameterField result;
			if (this.m_Parameters == null)
			{
				int num = this.FindIndexOf(name, subreportName);
				if (num < 0)
				{
					result = null;
				}
				else
				{
					result = this[num];
				}
			}
			else
			{
				result = this.m_Parameters[name, subreportName];
			}
			return result;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000126EC File Offset: 0x000116EC
		private int FindIndexOf(string name, string subreportName)
		{
			if (name == null)
			{
				name = string.Empty;
			}
			if (subreportName == null)
			{
				subreportName = string.Empty;
			}
			for (int i = 0; i < this.Count; i++)
			{
				ParameterField parameterField = (ParameterField)base[i];
				if (string.Compare(name, parameterField.ParameterFieldName, true) == 0)
				{
					if (parameterField.ReportName == null)
					{
						parameterField.ReportName = string.Empty;
					}
					if (string.Compare(subreportName, parameterField.ReportName, true) == 0)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00012798 File Offset: 0x00011798
		public override ArrayList GetRange(int index, int count)
		{
			if (this.m_Parameters == null)
			{
				return base.GetRange(index, count);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000127D4 File Offset: 0x000117D4
		public override int IndexOf(object value, int startIndex, int count)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.IndexOf(value, startIndex);
			}
			else
			{
				int i = 0;
				int num = startIndex;
				while (i < count)
				{
					if (this.m_Parameters[num].Equals(value))
					{
						return num;
					}
					i++;
					num++;
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001283C File Offset: 0x0001183C
		public override int IndexOf(object value, int startIndex)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.IndexOf(value, startIndex);
			}
			else
			{
				for (int i = startIndex; i < this.m_Parameters.Count; i++)
				{
					if (this.m_Parameters[i].Equals(value))
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000128A8 File Offset: 0x000118A8
		public override int IndexOf(object value)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.IndexOf(value);
			}
			else
			{
				result = this.m_Parameters.IndexOf(value);
			}
			return result;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000128E4 File Offset: 0x000118E4
		public override void Insert(int index, object value)
		{
			if (this.m_Parameters == null)
			{
				base.Insert(index, value);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00012920 File Offset: 0x00011920
		public override void InsertRange(int index, ICollection c)
		{
			if (this.m_Parameters == null)
			{
				base.InsertRange(index, c);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001295C File Offset: 0x0001195C
		public override int LastIndexOf(object value, int startIndex, int count)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.LastIndexOf(value);
			}
			else if (count < 1 || count > this.m_Parameters.Count)
			{
				result = -1;
			}
			else
			{
				for (int i = count - 1; i >= 0; i--)
				{
					if (this.m_Parameters[i].Equals(value))
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000129E4 File Offset: 0x000119E4
		public override int LastIndexOf(object value, int startIndex)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.LastIndexOf(value, startIndex);
			}
			else
			{
				result = this.LastIndexOf(value, startIndex, this.m_Parameters.Count);
			}
			return result;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00012A28 File Offset: 0x00011A28
		public override int LastIndexOf(object value)
		{
			int result;
			if (this.m_Parameters == null)
			{
				result = base.LastIndexOf(value);
			}
			else
			{
				result = this.LastIndexOf(value, 0, this.m_Parameters.Count);
			}
			return result;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00012A6C File Offset: 0x00011A6C
		public void Merge(ParameterFields sourceParamFields)
		{
			for (int i = 0; i < sourceParamFields.Count; i++)
			{
				ParameterField parameterField = sourceParamFields[i];
				int num = this.FindIndexOf(parameterField.ParameterFieldName, parameterField.ReportName);
				if (num >= 0)
				{
					base[num] = parameterField;
				}
				else
				{
					this.Add(parameterField);
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00012AD0 File Offset: 0x00011AD0
		public override void Remove(object obj)
		{
			if (this.m_Parameters == null)
			{
				base.Remove(obj);
			}
			else
			{
				this.m_Parameters.Remove(obj);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00012B0C File Offset: 0x00011B0C
		public override void RemoveAt(int index)
		{
			if (this.m_Parameters == null)
			{
				base.RemoveAt(index);
			}
			else
			{
				this.m_Parameters.RemoveAt(index);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00012B48 File Offset: 0x00011B48
		public override void RemoveRange(int index, int count)
		{
			if (this.m_Parameters == null)
			{
				base.RemoveRange(index, count);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00012B84 File Offset: 0x00011B84
		public override void Reverse(int index, int count)
		{
			if (this.m_Parameters == null)
			{
				base.Reverse(index, count);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00012BC0 File Offset: 0x00011BC0
		public override void Reverse()
		{
			if (this.m_Parameters == null)
			{
				base.Reverse();
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00012BFC File Offset: 0x00011BFC
		public override void SetRange(int index, ICollection c)
		{
			if (this.m_Parameters == null)
			{
				base.SetRange(index, c);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00012C38 File Offset: 0x00011C38
		public override void Sort(int index, int count, IComparer comparer)
		{
			if (this.m_Parameters == null)
			{
				base.Sort(index, count, comparer);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00012C78 File Offset: 0x00011C78
		public override void Sort(IComparer comparer)
		{
			if (this.m_Parameters == null)
			{
				base.Sort(comparer);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00012CB4 File Offset: 0x00011CB4
		public override void Sort()
		{
			if (this.m_Parameters == null)
			{
				base.Sort();
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00012CF0 File Offset: 0x00011CF0
		public override Array ToArray(Type type)
		{
			Array result;
			if (this.m_Parameters == null)
			{
				result = base.ToArray(type);
			}
			else
			{
				object[] array = new object[this.m_Parameters.Count];
				this.m_Parameters.CopyTo(array, 0);
				Array array2 = Array.CreateInstance(type, this.m_Parameters.Count);
				Array.Copy(array, array2, 0);
				result = array2;
			}
			return result;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00012D5C File Offset: 0x00011D5C
		public override object[] ToArray()
		{
			object[] result;
			if (this.m_Parameters == null)
			{
				result = base.ToArray();
			}
			else
			{
				object[] array = new object[this.m_Parameters.Count];
				this.m_Parameters.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x04000E31 RID: 3633
		private IParameters m_Parameters = null;
	}
}
