using System;
using System.Text.RegularExpressions;
using SolrNet.Exceptions;

namespace SolrNet
{
	// Token: 0x02000110 RID: 272
	public class SortOrder
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00014792 File Offset: 0x00012992
		public SortOrder(string fieldName)
		{
			this.fieldName = fieldName;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000147AB File Offset: 0x000129AB
		public SortOrder(string fieldName, Order order) : this(fieldName)
		{
			this.order = order;
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x000147C0 File Offset: 0x000129C0
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000147D8 File Offset: 0x000129D8
		public Order Order
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000147F0 File Offset: 0x000129F0
		public override string ToString()
		{
			return string.Format("{0} {1}", this.FieldName, this.Order.ToString().ToLower());
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00014828 File Offset: 0x00012A28
		public static SortOrder Parse(string s)
		{
			SortOrder result;
			if (string.IsNullOrEmpty(s))
			{
				result = null;
			}
			else
			{
				try
				{
					string[] array = SortOrder.parseRx.Split(s.Trim());
					string text = array[0];
					if (array.Length > 1)
					{
						Order order = (Order)Enum.Parse(typeof(Order), array[1].ToUpper());
						result = new SortOrder(text, order);
					}
					else
					{
						result = new SortOrder(text);
					}
				}
				catch (Exception innerException)
				{
					throw new InvalidSortOrderException(innerException);
				}
			}
			return result;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000148C0 File Offset: 0x00012AC0
		public bool Equals(SortOrder other)
		{
			return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || (object.Equals(other.fieldName, this.fieldName) && object.Equals(other.order, this.order)));
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001492C File Offset: 0x00012B2C
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (!(obj.GetType() != typeof(SortOrder)) && this.Equals((SortOrder)obj)));
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00014994 File Offset: 0x00012B94
		public override int GetHashCode()
		{
			return ((this.fieldName != null) ? this.fieldName.GetHashCode() : 0) * 397 ^ this.order.GetHashCode();
		}

		// Token: 0x0400020B RID: 523
		private readonly string fieldName;

		// Token: 0x0400020C RID: 524
		private readonly Order order = Order.ASC;

		// Token: 0x0400020D RID: 525
		private static readonly Regex parseRx = new Regex("\\s+", RegexOptions.Compiled);
	}
}
