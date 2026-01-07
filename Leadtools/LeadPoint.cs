using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Stores two integer numbers that represent the coordinates of a point (X and Y). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Various parts of the LEADTOOLS toolkit require a structure that represents a point with an X and Y values.
	///       Although the .NET framework contains many structures that can be used for this such as <strong>System.Drawing.Point</strong> and <strong>System.Windows.Point</strong> they
	///       are tied to a specific platform (GDI+ and WPF/Silverlight in the previous case).</para>
	///   <para>The <see cref="T:Leadtools.LeadPoint" /> structure specifies a platform independent representation of a point. If required, you can convert <see cref="T:Leadtools.LeadPoint" />
	///       to a platform independent point.</para>
	///   <para>To convert a GDI+ System.Drawing.Point (source) to LeadPoint, use the following code:</para>
	///   <para>
	///     <c>LeadPoint dest = new LeadPoint(source.X, source.Y)</c>
	///   </para>
	///   <para>To convert a LeadPoint (source) to GDI+ System.Drawing.Point, use the following code:</para>
	///   <para>
	///     <c>System.Drawing.Point dest = new System.Drawing.Point(source.X, source.Y)</c>
	///   </para>
	///   <para>To convert a WPF System.Windows.Point (source) to LeadPoint, use the following code:</para>
	///   <para>
	///     <c>LeadPoint dest = new LeadPoint((int)source.X, (int)source.Y)</c>
	///   </para>
	///   <para>To convert a LeadPoint (source) to WPF System.Windows.Point, use the following code:</para>
	///   <para>
	///     <c>System.Windows.Point dest = new System.Windows.Point(source.X, source.Y)</c>
	///   </para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000257 RID: 599
	[DataContract(Name = "LeadPoint")]
	[TypeConverter(typeof(LeadPointConverter))]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LeadPoint : IFormattable
	{
		/// <summary>Represents a new instance of the <see cref="T:Leadtools.LeadPoint" /> with uninitialized members. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of the <see cref="T:Leadtools.LeadPoint" /> with uninitialized members.
		///       </value>
		/// <para>An empty <see cref="T:Leadtools.LeadPoint" /> has coordinates value of zero for both <see cref="P:Leadtools.LeadPoint.X" /> and <see cref="P:Leadtools.LeadPoint.Y" />.</para>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00004A80 File Offset: 0x00003E80
		public static LeadPoint Empty
		{
			get
			{
				LeadPoint result;
				result.a = 0;
				result.b = 0;
				return result;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:Leadtools.LeadPoint" /> structure is empty. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if this <see cref="T:Leadtools.LeadPoint" /> structure is empty; <strong>false</strong>, otherwise.</value>
		/// <remarks>
		///   <para>An empty <see cref="T:Leadtools.LeadPoint" /> has coordinates value of zero for both <see cref="P:Leadtools.LeadPoint.X" /> and <see cref="P:Leadtools.LeadPoint.Y" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00004AA0 File Offset: 0x00003EA0
		[Browsable(false)]
		[XmlIgnore]
		public bool IsEmpty
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				int num;
				if (this.a == 0 && this.b == 0)
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
				return (byte)num != 0;
			}
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.LeadPoint" /> structure object with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="x">
		///       Specifies the X-coordinate of the <see cref="T:Leadtools.LeadPoint" />.
		///       </param>
		/// <param name="y">
		///       Specifies the Y-coordinate of the <see cref="T:Leadtools.LeadPoint" />.
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006D6 RID: 1750 RVA: 0x00004B0C File Offset: 0x00003F0C
		public LeadPoint(int x, int y)
		{
			this.a = x;
			this.b = y;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00004AC8 File Offset: 0x00003EC8
		internal unsafe LeadPoint(tagPOINT value)
		{
			this.a = value;
			this.b = *(ref value + 4);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00004AC8 File Offset: 0x00003EC8
		internal unsafe void FromUnmanaged(tagPOINT value)
		{
			this.a = value;
			this.b = *(ref value + 4);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00004AEC File Offset: 0x00003EEC
		internal unsafe void ToUnmanaged(tagPOINT* value)
		{
			*value = this.a;
			*(value + 4L) = this.b;
		}

		/// <summary>Gets or sets a value that represents the X coordinate for this <see cref="T:Leadtools.LeadPoint" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The x-coordinate of this <see cref="T:Leadtools.LeadPoint" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00004B28 File Offset: 0x00003F28
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x00004B3C File Offset: 0x00003F3C
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		public int X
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

		/// <summary>Gets or sets a value that represents the Y coordinate for this <see cref="T:Leadtools.LeadPoint" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The y-coordinate of this <see cref="T:Leadtools.LeadPoint" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00004B50 File Offset: 0x00003F50
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x00004B64 File Offset: 0x00003F64
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		public int Y
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadPoint" /> contains the same coordinates as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadPoint" /> on the left side of the comparison operator.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadPoint" /> on the right side of the comparison operator.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadPoint" /> have the same coordinates; <strong>false</strong>, otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006DE RID: 1758 RVA: 0x00004C4C File Offset: 0x0000404C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadPoint left, LeadPoint right)
		{
			int num;
			if (left.a == right.a && left.b == right.b)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadPoint" /> does not contain the same coordinates as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadPoint" /> on the left side of the comparison operator.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadPoint" /> on the right side of the comparison operator.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadPoint" /> do not have the same  coordinates; <strong>false</strong>, otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006DF RID: 1759 RVA: 0x00004B78 File Offset: 0x00003F78
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadPoint left, LeadPoint right)
		{
			LeadPoint leadPoint = right;
			LeadPoint leadPoint2 = left;
			int num;
			if (leadPoint2.a == leadPoint.a && leadPoint2.b == leadPoint.b)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (((byte)num == 0) ? 1 : 0) != 0;
		}

		/// <summary>Specifies whether two <see cref="T:Leadtools.LeadPoint" /> objects contain the same coordinates. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="point1">
		///       The first <see cref="T:Leadtools.LeadPoint" /> object to use in the comparison.
		///       </param>
		/// <param name="point2">
		///       The second <see cref="T:Leadtools.LeadPoint" /> object to use in the comparison.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadPoint" /> objects have the same coordinates; otherwise, it is <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006E0 RID: 1760 RVA: 0x00004C4C File Offset: 0x0000404C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadPoint point1, LeadPoint point2)
		{
			int num;
			if (point1.a == point2.a && point1.b == point2.b)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadPoint" /> contains the same coordinates as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="obj">
		///       The object to be used in the comparison with the current object.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadPoint" /> have the same coordinates; <strong>false</strong>, otherwise.</returns>
		/// <remarks>
		///   <para>For more information refer to <see cref="M:System.Object.Equals(System.Object)" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x060006E1 RID: 1761 RVA: 0x00004BB8 File Offset: 0x00003FB8
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadPoint))
			{
				LeadPoint leadPoint = (LeadPoint)obj;
				int num;
				if (leadPoint.a == this.a && leadPoint.b == this.b)
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
				return (byte)num != 0;
			}
			return false;
		}

		/// <summary>Returns a hash code for this <see cref="T:Leadtools.LeadPoint" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>For information about this method., see <see cref="M:System.Object.GetHashCode" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x060006E2 RID: 1762 RVA: 0x00004C10 File Offset: 0x00004010
		public sealed override int GetHashCode()
		{
			return this.b ^ this.a;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.LeadPoint" /> object with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="x">
		///       Specifies the X-coordinate of the <see cref="T:Leadtools.LeadPoint" />.
		///       </param>
		/// <param name="y">
		///       Specifies the Y-coordinate of the <see cref="T:Leadtools.LeadPoint" />.
		///       </param>
		/// <returns>A <see cref="T:Leadtools.LeadPoint" /> object with <see cref="P:Leadtools.LeadPoint.X" /> set to <paramref name="x" /> and <see cref="P:Leadtools.LeadPoint.Y" /> set to <paramref name="y" />.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006E3 RID: 1763 RVA: 0x00004C2C File Offset: 0x0000402C
		public static LeadPoint Create(int x, int y)
		{
			LeadPoint result;
			result.a = x;
			result.b = y;
			return result;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00004C84 File Offset: 0x00004084
		public static LeadPoint Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			int num = Convert.ToInt32(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			LeadPoint result;
			result.a = Convert.ToInt32(value, invariantEnglishUS);
			result.b = num;
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00004D04 File Offset: 0x00004104
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00004CEC File Offset: 0x000040EC
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		/// <summary>Converts this <see cref="T:Leadtools.LeadPoint" /> to a human-readable string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006E7 RID: 1767 RVA: 0x00004CD4 File Offset: 0x000040D4
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00004D1C File Offset: 0x0000411C
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = LeadTokenizerHelper.GetNumericListSeparator(provider);
			string[] values = new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				numericListSeparator,
				this.a,
				this.b
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00028090 File Offset: 0x00027490
		public LeadPointD ToLeadPointD()
		{
			LeadPointD result = new LeadPointD((double)this.a, (double)this.b);
			return result;
		}

		// Token: 0x04000809 RID: 2057
		private int a;

		// Token: 0x0400080A RID: 2058
		private int b;
	}
}
