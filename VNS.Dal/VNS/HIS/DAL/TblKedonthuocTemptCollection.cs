using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AB RID: 427
	[Serializable]
	public class TblKedonthuocTemptCollection : ActiveList<TblKedonthuocTempt, TblKedonthuocTemptCollection>
	{
		// Token: 0x060032D1 RID: 13009 RVA: 0x000C8344 File Offset: 0x000C6544
		public TblKedonthuocTemptCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TblKedonthuocTempt tblKedonthuocTempt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tblKedonthuocTempt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tblKedonthuocTempt, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(tblKedonthuocTempt);
						break;
					}
				}
			}
			return this;
		}
	}
}
