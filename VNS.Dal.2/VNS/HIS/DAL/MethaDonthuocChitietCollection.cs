using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public class MethaDonthuocChitietCollection : ActiveList<MethaDonthuocChitiet, MethaDonthuocChitietCollection>
	{
		// Token: 0x06002E5D RID: 11869 RVA: 0x000B0E68 File Offset: 0x000AF068
		public MethaDonthuocChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				MethaDonthuocChitiet methaDonthuocChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = methaDonthuocChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(methaDonthuocChitiet, null);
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
						base.Remove(methaDonthuocChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
