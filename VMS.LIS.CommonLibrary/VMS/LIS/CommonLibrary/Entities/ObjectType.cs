using System;
using SubSonic;
using VietBaIT.HISLink.DataAccessLayer;

namespace VMS.LIS.CommonLibrary.Entities
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class ObjectType
	{
		// Token: 0x0600025D RID: 605 RVA: 0x000142E8 File Offset: 0x000124E8
		public ObjectType()
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000142F3 File Offset: 0x000124F3
		private ObjectType(LObjectType objectType)
		{
			this.objectType = objectType;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00014308 File Offset: 0x00012508
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00014325 File Offset: 0x00012525
		public short ObjectTypID
		{
			get
			{
				return this.objectType.ObjectTypeId;
			}
			set
			{
				this.objectType.ObjectTypeId = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00014338 File Offset: 0x00012538
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00014355 File Offset: 0x00012555
		public string ObjectTypeName
		{
			get
			{
				return this.objectType.ObjectTypeName;
			}
			set
			{
				this.objectType.ObjectTypeName = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00014368 File Offset: 0x00012568
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00014385 File Offset: 0x00012585
		public short Order
		{
			get
			{
				return this.objectType.IntOrder;
			}
			set
			{
				this.objectType.IntOrder = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00014398 File Offset: 0x00012598
		// (set) Token: 0x06000266 RID: 614 RVA: 0x000143B5 File Offset: 0x000125B5
		public string Description
		{
			get
			{
				return this.objectType.SDesc;
			}
			set
			{
				this.objectType.SDesc = value;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000143C8 File Offset: 0x000125C8
		public ObjectType GetByID(int objectTypeID)
		{
			ObjectType result = null;
			LObjectType lobjectType = ReadOnlyRecord<LObjectType>.FetchByID(objectTypeID);
			if (lobjectType != null)
			{
				result = new ObjectType(lobjectType);
			}
			return result;
		}

		// Token: 0x040000E0 RID: 224
		private LObjectType objectType;
	}
}
