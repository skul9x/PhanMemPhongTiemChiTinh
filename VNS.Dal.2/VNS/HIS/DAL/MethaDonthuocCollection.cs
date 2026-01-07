using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000152 RID: 338
	[Serializable]
	public class MethaDonthuocCollection : ActiveList<MethaDonthuoc, MethaDonthuocCollection>
	{
		// Token: 0x06002DBB RID: 11707 RVA: 0x000AE6EC File Offset: 0x000AC8EC
		public MethaDonthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				MethaDonthuoc methaDonthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = methaDonthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(methaDonthuoc, null);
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
						base.Remove(methaDonthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
