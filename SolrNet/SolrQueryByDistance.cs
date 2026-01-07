using System;
using System.Globalization;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x0200009D RID: 157
	public class SolrQueryByDistance : ISelfSerializingQuery, ISolrQuery
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000B0BC File Offset: 0x000092BC
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000B0D3 File Offset: 0x000092D3
		public string FieldName { get; private set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000B0DC File Offset: 0x000092DC
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000B0F3 File Offset: 0x000092F3
		public Location Location { get; private set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000B0FC File Offset: 0x000092FC
		[Obsolete("Use the Location property instead")]
		public double PointLatitude
		{
			get
			{
				return this.Location.Latitude;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000B11C File Offset: 0x0000931C
		[Obsolete("Use the Location property instead")]
		public double PointLongitude
		{
			get
			{
				return this.Location.Longitude;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000B13C File Offset: 0x0000933C
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000B153 File Offset: 0x00009353
		public double DistanceFromPoint { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000B15C File Offset: 0x0000935C
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000B173 File Offset: 0x00009373
		public CalculationAccuracy Accuracy { get; private set; }

		// Token: 0x06000362 RID: 866 RVA: 0x0000B17C File Offset: 0x0000937C
		[Obsolete("Use the constructor with the Location parameter")]
		public SolrQueryByDistance(string fieldName, double pointLatitude, double pointLongitude, double distance) : this(fieldName, pointLatitude, pointLongitude, distance, CalculationAccuracy.Radius)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000B18D File Offset: 0x0000938D
		public SolrQueryByDistance(string fieldName, Location location, double distance) : this(fieldName, location, distance, CalculationAccuracy.Radius)
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000B19C File Offset: 0x0000939C
		public SolrQueryByDistance(string fieldName, Location location, double distance, CalculationAccuracy accuracy)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				throw new ArgumentNullException("fieldName");
			}
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			if (distance <= 0.0)
			{
				throw new ArgumentOutOfRangeException("distance", "Distance must be greater than zero.");
			}
			this.FieldName = fieldName;
			this.Location = location;
			this.DistanceFromPoint = distance;
			this.Accuracy = accuracy;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000B221 File Offset: 0x00009421
		[Obsolete("Use the constructor with the Location parameter")]
		public SolrQueryByDistance(string fieldName, double pointLatitude, double pointLongitude, double distance, CalculationAccuracy accuracy) : this(fieldName, new Location(pointLatitude, pointLongitude), distance, accuracy)
		{
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000B238 File Offset: 0x00009438
		public string Query
		{
			get
			{
				string text = (this.Accuracy == CalculationAccuracy.Radius) ? "{!geofilt" : "{!bbox";
				return string.Concat(new string[]
				{
					text,
					" pt=",
					this.Location.ToString(),
					" sfield=",
					this.FieldName,
					" d=",
					this.DistanceFromPoint.ToString(CultureInfo.InvariantCulture),
					"}"
				});
			}
		}
	}
}
