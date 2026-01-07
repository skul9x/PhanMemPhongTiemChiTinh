using System;
using System.Collections;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000141 RID: 321
	[XmlInclude(typeof(ParameterValue))]
	[XmlRoot]
	[CLSCompliant(true)]
	public class ParameterValues : ArrayList
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x0001351C File Offset: 0x0001251C
		public ParameterValues()
		{
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00013530 File Offset: 0x00012530
		public ParameterValues(ICollection values) : base(values)
		{
			if (values is ParameterValues)
			{
				this.m_ParameterValues = ((ParameterValues)values).m_ParameterValues;
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00013571 File Offset: 0x00012571
		public ParameterValues(IParameterValues values)
		{
			this.m_ParameterValues = values;
		}

		// Token: 0x170000FE RID: 254
		public ParameterValue this[int index]
		{
			get
			{
				ParameterValue result;
				if (this.m_ParameterValues == null)
				{
					object obj = base[index];
					result = (ParameterValue)obj;
				}
				else
				{
					result = this.m_ParameterValues[index];
				}
				return result;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x000135D0 File Offset: 0x000125D0
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00013608 File Offset: 0x00012608
		public override int Capacity
		{
			get
			{
				int result;
				if (this.m_ParameterValues == null)
				{
					result = base.Capacity;
				}
				else
				{
					result = this.m_ParameterValues.Count;
				}
				return result;
			}
			set
			{
				if (this.m_ParameterValues == null)
				{
					base.Capacity = value;
					return;
				}
				throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00013644 File Offset: 0x00012644
		public override int Count
		{
			get
			{
				int count;
				if (this.m_ParameterValues == null)
				{
					count = base.Count;
				}
				else
				{
					count = this.m_ParameterValues.Count;
				}
				return count;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001367C File Offset: 0x0001267C
		public override int Add(object parameterValue)
		{
			if (parameterValue is ParameterValue)
			{
				return this.Add((ParameterValue)parameterValue);
			}
			throw new ArgumentException(SharedSys.GetString("IDS_INVALID_OBJECT_TYPE"));
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000136BC File Offset: 0x000126BC
		public virtual int Add(ParameterValue parameterValue)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.Add(parameterValue);
			}
			else
			{
				result = this.m_ParameterValues.Add(parameterValue);
			}
			return result;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000136F8 File Offset: 0x000126F8
		public virtual ParameterDiscreteValue AddValue(object value)
		{
			ParameterDiscreteValue result;
			if (this.m_ParameterValues == null)
			{
				ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
				parameterDiscreteValue.Value = value;
				base.Add(parameterDiscreteValue);
				result = parameterDiscreteValue;
			}
			else
			{
				result = this.m_ParameterValues.AddValue(value);
			}
			return result;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00013744 File Offset: 0x00012744
		public override void AddRange(ICollection c)
		{
			if (this.m_ParameterValues == null)
			{
				base.AddRange(c);
			}
			else
			{
				this.m_ParameterValues.AddRange(c);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00013780 File Offset: 0x00012780
		public virtual ParameterRangeValue AddRange(object lowerBound, object upperBound, RangeBoundType lowerBoundType, RangeBoundType upperBoundType)
		{
			ParameterRangeValue result;
			if (this.m_ParameterValues == null)
			{
				ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
				parameterRangeValue.StartValue = lowerBound;
				parameterRangeValue.EndValue = upperBound;
				parameterRangeValue.UpperBoundType = upperBoundType;
				parameterRangeValue.LowerBoundType = lowerBoundType;
				base.Add(parameterRangeValue);
				result = parameterRangeValue;
			}
			else
			{
				result = this.m_ParameterValues.AddRangeValue(lowerBound, upperBound, lowerBoundType, upperBoundType);
			}
			return result;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000137E8 File Offset: 0x000127E8
		public override int BinarySearch(int index, int count, object value, IComparer comparer)
		{
			if (this.m_ParameterValues == null)
			{
				return base.BinarySearch(index, count, value, comparer);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00013828 File Offset: 0x00012828
		public override int BinarySearch(object value, IComparer comparer)
		{
			if (this.m_ParameterValues == null)
			{
				return base.BinarySearch(value, comparer);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00013864 File Offset: 0x00012864
		public override int BinarySearch(object value)
		{
			if (this.m_ParameterValues == null)
			{
				return base.BinarySearch(value);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000138A0 File Offset: 0x000128A0
		public override void Clear()
		{
			if (this.m_ParameterValues == null)
			{
				base.Clear();
			}
			else
			{
				this.m_ParameterValues.Clear();
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000138D8 File Offset: 0x000128D8
		public override object Clone()
		{
			return new ParameterValues(this);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000138F0 File Offset: 0x000128F0
		public override bool Contains(object item)
		{
			bool result;
			if (this.m_ParameterValues == null)
			{
				result = base.Contains(item);
			}
			else
			{
				result = this.m_ParameterValues.Contains(item);
			}
			return result;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001392C File Offset: 0x0001292C
		public override void CopyTo(int index, Array array, int arrayIndex, int count)
		{
			if (this.m_ParameterValues == null)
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
					array.SetValue(this.m_ParameterValues[num], num2);
					i++;
					num++;
					num2++;
				}
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00013990 File Offset: 0x00012990
		public override void CopyTo(Array array, int arrayIndex)
		{
			if (this.m_ParameterValues == null)
			{
				base.CopyTo(array, arrayIndex);
			}
			else
			{
				this.m_ParameterValues.CopyTo(array, arrayIndex);
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000139CC File Offset: 0x000129CC
		public override void CopyTo(Array array)
		{
			if (this.m_ParameterValues == null)
			{
				base.CopyTo(array);
			}
			else
			{
				this.m_ParameterValues.CopyTo(array, 0);
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00013A08 File Offset: 0x00012A08
		public override bool Equals(object obj)
		{
			bool result;
			if (this.m_ParameterValues == null)
			{
				if (obj is ParameterValues)
				{
					ParameterValues parameterValues = (ParameterValues)obj;
					if (this.Count != parameterValues.Count)
					{
						result = false;
					}
					else
					{
						for (int i = 0; i < this.Count; i++)
						{
							if (!object.Equals(this[i], parameterValues[i]))
							{
								return false;
							}
						}
						result = true;
					}
				}
				else
				{
					result = (obj is IParameterValues && obj.Equals(this));
				}
			}
			else
			{
				result = this.m_ParameterValues.Equals(obj);
			}
			return result;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00013AC4 File Offset: 0x00012AC4
		public override IEnumerator GetEnumerator(int index, int count)
		{
			if (this.m_ParameterValues == null)
			{
				return base.GetEnumerator();
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00013B00 File Offset: 0x00012B00
		public override IEnumerator GetEnumerator()
		{
			IEnumerator enumerator;
			if (this.m_ParameterValues == null)
			{
				enumerator = base.GetEnumerator();
			}
			else
			{
				enumerator = this.m_ParameterValues.GetEnumerator();
			}
			return enumerator;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00013B38 File Offset: 0x00012B38
		public override ArrayList GetRange(int index, int count)
		{
			if (this.m_ParameterValues == null)
			{
				return base.GetRange(index, count);
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00013B74 File Offset: 0x00012B74
		public override int IndexOf(object value, int startIndex, int count)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.IndexOf(value, startIndex);
			}
			else
			{
				int i = 0;
				int num = startIndex;
				while (i < count)
				{
					if (this.m_ParameterValues[num].Equals(value))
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

		// Token: 0x060004C7 RID: 1223 RVA: 0x00013BDC File Offset: 0x00012BDC
		public override int IndexOf(object value, int startIndex)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.IndexOf(value, startIndex);
			}
			else
			{
				for (int i = startIndex; i < this.m_ParameterValues.Count; i++)
				{
					if (this.m_ParameterValues[i].Equals(value))
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00013C48 File Offset: 0x00012C48
		public override int IndexOf(object value)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.IndexOf(value);
			}
			else
			{
				result = this.m_ParameterValues.IndexOf(value);
			}
			return result;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00013C84 File Offset: 0x00012C84
		public override void Insert(int index, object parameterValue)
		{
			if (parameterValue is ParameterValue)
			{
				this.Insert(index, (ParameterValue)parameterValue);
				return;
			}
			throw new ArgumentException(SharedSys.GetString("IDS_INVALID_OBJECT_TYPE"));
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00013CC8 File Offset: 0x00012CC8
		public void Insert(int index, ParameterValue value)
		{
			if (this.m_ParameterValues == null)
			{
				base.Insert(index, value);
			}
			else
			{
				this.m_ParameterValues.Insert(index, value);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00013D04 File Offset: 0x00012D04
		public override void InsertRange(int index, ICollection c)
		{
			if (this.m_ParameterValues == null)
			{
				base.InsertRange(index, c);
			}
			else
			{
				this.m_ParameterValues.InsertRange(index, c);
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00013D40 File Offset: 0x00012D40
		public override int LastIndexOf(object value, int startIndex, int count)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.LastIndexOf(value);
			}
			else if (count < 1 || count > this.m_ParameterValues.Count)
			{
				result = -1;
			}
			else
			{
				for (int i = count - 1; i >= 0; i--)
				{
					if (this.m_ParameterValues[i].Equals(value))
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00013DC8 File Offset: 0x00012DC8
		public override int LastIndexOf(object value, int startIndex)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = base.LastIndexOf(value, startIndex);
			}
			else
			{
				result = this.LastIndexOf(value, startIndex, this.m_ParameterValues.Count);
			}
			return result;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00013E0C File Offset: 0x00012E0C
		public override int LastIndexOf(object value)
		{
			int result;
			if (this.m_ParameterValues == null)
			{
				result = this.LastIndexOf(value);
			}
			else
			{
				result = this.LastIndexOf(value, 0, this.m_ParameterValues.Count);
			}
			return result;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00013E50 File Offset: 0x00012E50
		public override void Remove(object obj)
		{
			if (this.m_ParameterValues == null)
			{
				base.Remove(obj);
			}
			else
			{
				this.m_ParameterValues.Remove(obj);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00013E8C File Offset: 0x00012E8C
		public override void RemoveAt(int index)
		{
			if (this.m_ParameterValues == null)
			{
				base.RemoveAt(index);
			}
			else
			{
				this.m_ParameterValues.RemoveAt(index);
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00013EC8 File Offset: 0x00012EC8
		public override void RemoveRange(int index, int count)
		{
			if (this.m_ParameterValues == null)
			{
				base.RemoveRange(index, count);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00013F04 File Offset: 0x00012F04
		public override void Reverse(int index, int count)
		{
			if (this.m_ParameterValues == null)
			{
				base.Reverse(index, count);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00013F40 File Offset: 0x00012F40
		public override void Reverse()
		{
			if (this.m_ParameterValues == null)
			{
				base.Reverse();
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00013F7C File Offset: 0x00012F7C
		public override void SetRange(int index, ICollection c)
		{
			if (this.m_ParameterValues == null)
			{
				base.SetRange(index, c);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00013FB8 File Offset: 0x00012FB8
		public override void Sort(int index, int count, IComparer comparer)
		{
			if (this.m_ParameterValues == null)
			{
				base.Sort(index, count, comparer);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00013FF8 File Offset: 0x00012FF8
		public override void Sort(IComparer comparer)
		{
			if (this.m_ParameterValues == null)
			{
				base.Sort(comparer);
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00014034 File Offset: 0x00013034
		public override void Sort()
		{
			if (this.m_ParameterValues == null)
			{
				base.Sort();
				return;
			}
			throw new NotSupportedException(SharedSys.GetString("IDS_PARAMETER_NOT_IMPLEMENTED"));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00014070 File Offset: 0x00013070
		public override Array ToArray(Type type)
		{
			Array result;
			if (this.m_ParameterValues == null)
			{
				result = base.ToArray(type);
			}
			else
			{
				object[] array = new object[this.m_ParameterValues.Count];
				this.m_ParameterValues.CopyTo(array, 0);
				Array array2 = Array.CreateInstance(type, this.m_ParameterValues.Count);
				Array.Copy(array, array2, 0);
				result = array2;
			}
			return result;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000140DC File Offset: 0x000130DC
		public override object[] ToArray()
		{
			object[] result;
			if (this.m_ParameterValues == null)
			{
				result = base.ToArray();
			}
			else
			{
				object[] array = new object[this.m_ParameterValues.Count];
				this.m_ParameterValues.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001412C File Offset: 0x0001312C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000E3C RID: 3644
		private IParameterValues m_ParameterValues = null;
	}
}
