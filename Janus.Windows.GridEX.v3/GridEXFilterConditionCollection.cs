using System;
using System.Collections;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000D8 RID: 216
	public class GridEXFilterConditionCollection : JanusConditionCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x00088405 File Offset: 0x00086605
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00088408 File Offset: 0x00086608
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x0008840B File Offset: 0x0008660B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x00088418 File Offset: 0x00086618
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				gridEXFilterCondition.a = this.b().a;
				propertyValue.DeserializeObject(gridEXFilterCondition);
				base.BaseAdd(gridEXFilterCondition);
				num++;
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00088490 File Offset: 0x00086690
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXFilterCondition value = (GridEXFilterCondition)obj;
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x00088500 File Offset: 0x00086700
		internal GridEXFilterConditionCollection(GridEXFilterCondition owner) : base(owner)
		{
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00088509 File Offset: 0x00086709
		internal GridEXFilterCondition a()
		{
			return (GridEXFilterCondition)this.owner;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00088516 File Offset: 0x00086716
		internal void a(GridEXFilterCondition A_1)
		{
			this.owner = A_1;
		}

		// Token: 0x17000433 RID: 1075
		public GridEXFilterCondition this[int index]
		{
			get
			{
				return (GridEXFilterCondition)base.BaseGet(index);
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0008852D File Offset: 0x0008672D
		public int IndexOf(GridEXFilterCondition condition)
		{
			return ((IList)this).IndexOf(condition);
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x00088536 File Offset: 0x00086736
		internal GridEXFilterCondition b()
		{
			return this.a();
		}
	}
}
