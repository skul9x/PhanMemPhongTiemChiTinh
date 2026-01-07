using System;
using System.Globalization;

namespace SolrNet
{
	// Token: 0x0200005A RID: 90
	public class Location : IEquatable<Location>, IFormattable
	{
		// Token: 0x06000190 RID: 400 RVA: 0x000054EC File Offset: 0x000036EC
		public Location(double latitude, double longitude)
		{
			if (!Location.IsValidLatitude(latitude))
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, "Invalid latitude '{0}'. Valid values are between -90 and 90", new object[]
				{
					latitude
				}));
			}
			if (!Location.IsValidLongitude(longitude))
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, "Invalid longitude '{0}'. Valid values are between -180 and 180", new object[]
				{
					longitude
				}));
			}
			this.Latitude = latitude;
			this.Longitude = longitude;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00005570 File Offset: 0x00003770
		public static bool IsValidLatitude(double latitude)
		{
			return latitude >= -90.0 && latitude <= 90.0;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000055A4 File Offset: 0x000037A4
		public static bool IsValidLongitude(double longitude)
		{
			return longitude >= -180.0 && longitude <= 180.0;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000055D8 File Offset: 0x000037D8
		public static Location TryCreate(double latitude, double longitude)
		{
			Location result;
			if (Location.IsValidLatitude(latitude) && Location.IsValidLongitude(longitude))
			{
				result = new Location(latitude, longitude);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00005610 File Offset: 0x00003810
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[]
			{
				this.Latitude,
				this.Longitude
			});
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00005658 File Offset: 0x00003858
		public bool Equals(Location other)
		{
			return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || (this.Latitude.Equals(other.Latitude) && this.Longitude.Equals(other.Longitude)));
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000056BC File Offset: 0x000038BC
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (!(obj.GetType() != base.GetType()) && this.Equals((Location)obj)));
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000571C File Offset: 0x0000391C
		public override int GetHashCode()
		{
			return this.Latitude.GetHashCode() * 397 ^ this.Longitude.GetHashCode();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00005754 File Offset: 0x00003954
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return this.ToString();
		}

		// Token: 0x040000A1 RID: 161
		public readonly double Latitude;

		// Token: 0x040000A2 RID: 162
		public readonly double Longitude;
	}
}
