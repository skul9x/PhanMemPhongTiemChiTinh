using System;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x02000037 RID: 55
	public class JanusCustomGroupBase : JanusCollectionElement, ICollectionOwner, IJanusCustomGroup
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x000124FE File Offset: 0x000114FE
		protected JanusCustomGroupBase()
		{
			this.a = this.CreateGroupRows();
			this.a = string.Empty;
			this.a = CustomGroupType.ConditionalGroupRows;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00012524 File Offset: 0x00011524
		internal new JanusFieldBase[] a()
		{
			return this.BaseCompositeFields;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0001252C File Offset: 0x0001152C
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00012534 File Offset: 0x00011534
		protected JanusFieldBase[] BaseCompositeFields
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null)
				{
					IJanusTable janusTable = null;
					for (int i = 0; i < value.Length; i++)
					{
						if (value[i] == null)
						{
							throw new ArgumentException(global::a.a("ᒯᓒᓎᓕᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
						}
						IJanusField janusField = value[i];
						if (janusField.MultipleValues && value.Length > 1)
						{
							throw new ArgumentException(global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒉᓏᓒᓎᓕᓍᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᒬᓘᓖᓙᓘᓜᓒᓝᓎᒯᓒᓎᓕᓍᒉᓐᓛᓘᓞᓙᒗ"));
						}
						if (janusTable == null)
						{
							janusTable = janusField.Table;
						}
						else if (janusTable != janusField.Table)
						{
							throw new InvalidOperationException(global::a.a("ᒯᓒᓎᓕᓍᓜᒉᓒᓗᒉᓖᓞᓕᓝᓒᓙᓕᓎᒉᓏᓒᓎᓕᓍᓜᒉᓐᓛᓘᓞᓙᒉᓜᓑᓘᓞᓕᓍᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓝᓊᓋᓕᓎᒗ"));
						}
					}
				}
				this.a = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000125B7 File Offset: 0x000115B7
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x000125BF File Offset: 0x000115BF
		protected string BaseKey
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

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x000125C8 File Offset: 0x000115C8
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x000125D0 File Offset: 0x000115D0
		protected CustomGroupType BaseCustomGroupType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CustomGroupType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000125FF File Offset: 0x000115FF
		protected virtual JanusCustomGroupRowCollectionBase CreateGroupRows()
		{
			return JanusCustomGroupRowCollectionBase.a(this);
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00012607 File Offset: 0x00011607
		protected JanusCustomGroupRowCollectionBase BaseGroupRows
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001260F File Offset: 0x0001160F
		IJanusCustomGroupRowCollection IJanusCustomGroup.GroupRows
		{
			get
			{
				return this.BaseGroupRows;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00012617 File Offset: 0x00011617
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001261F File Offset: 0x0001161F
		CustomGroupType IJanusCustomGroup.CustomGroupType
		{
			get
			{
				return this.BaseCustomGroupType;
			}
			set
			{
				this.BaseCustomGroupType = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00012628 File Offset: 0x00011628
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00012630 File Offset: 0x00011630
		IJanusField[] IJanusCustomGroup.CompositeFields
		{
			get
			{
				return this.BaseCompositeFields;
			}
			set
			{
				if (value != null)
				{
					JanusFieldBase[] array = new JanusFieldBase[value.Length];
					for (int i = 0; i < value.Length; i++)
					{
						array[i] = (JanusFieldBase)value[i];
					}
					this.BaseCompositeFields = array;
					return;
				}
				this.BaseCompositeFields = null;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00012671 File Offset: 0x00011671
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00012679 File Offset: 0x00011679
		string IJanusCustomGroup.Key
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

		// Token: 0x060005D3 RID: 1491 RVA: 0x00012682 File Offset: 0x00011682
		void ICollectionOwner.OnCollectionChanged(object collection, CollectionChangeType change, object item)
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00012684 File Offset: 0x00011684
		CollectionChangingAction ICollectionOwner.OnCollectionChanging(JanusCollectionBase collection, CollectionChangeType change, object item)
		{
			return CollectionChangingAction.Continue;
		}

		// Token: 0x0400014A RID: 330
		private new CustomGroupType a;

		// Token: 0x0400014B RID: 331
		private new JanusCustomGroupRowCollectionBase a;

		// Token: 0x0400014C RID: 332
		private new JanusFieldBase[] a;

		// Token: 0x0400014D RID: 333
		private new string a;
	}
}
