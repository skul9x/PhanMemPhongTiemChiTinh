using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Stores two integer numbers that represents the size (Width and Height). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Various parts of the LEADTOOLS toolkit require a structure that represents a size with width and height values.
	///       Although the .NET framework contains many structures that can be used for this such as <strong>System.Drawing.Size</strong> and <strong>System.Windows.Size</strong> they
	///       are tied to a specific platform (GDI+ and WPF/Silverlight in the previous case).</para>
	///   <para>The <see cref="T:Leadtools.LeadSize" /> structure specifies a platform independent representation of a size. If required, you can convert <see cref="T:Leadtools.LeadSize" />
	///       to a platform independent size.</para>
	///   <para>To convert a GDI+ System.Drawing.Size (source) to LeadSize, use the following code:</para>
	///   <para>
	///     <c>LeadSize dest = new LeadSize(source.Width, source.Height)</c>
	///   </para>
	///   <para>To convert a LeadSize (source) to GDI+ System.Drawing.Size, use the following code:</para>
	///   <para>
	///     <c>System.Drawing.Size dest = new System.Drawing.Size(source.Width, source.Height)</c>
	///   </para>
	///   <para>To convert a WPF System.Windows.Size (source) to LeadSize, use the following code:</para>
	///   <para>
	///     <c>LeadSize dest = new LeadSize((int)source.Width, (int)source.Height)</c>
	///   </para>
	///   <para>To convert a LeadSize (source) to WPF System.Windows.Size, use the following code:</para>
	///   <para>
	///     <c>System.Windows.Size dest = new System.Windows.Size(source.Width, source.Height)</c>
	///   </para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000259 RID: 601
	[TypeConverter(typeof(LeadSizeConverter))]
	[DataContract(Name = "LeadSize")]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LeadSize : IFormattable
	{
		/// <summary>Represents a new instance of the <see cref="T:Leadtools.LeadSize" /> structure with uninitialized members. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of the <see cref="T:Leadtools.LeadSize" /> structure with uninitialized members.
		///       </value>
		/// <remarks>
		///   <para>An uninitialized <see cref="T:Leadtools.LeadSize" /> has a width and height value of zero.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00004E24 File Offset: 0x00004224
		public static LeadSize Empty
		{
			get
			{
				LeadSize result;
				result.a = 0;
				result.b = 0;
				return result;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:Leadtools.LeadSize" /> structure is empty. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if this <see cref="T:Leadtools.LeadSize" /> structure is empty; otherwise, <strong>false</strong>.</value>
		/// <remarks>
		///   <para>An uninitialized <see cref="T:Leadtools.LeadSize" /> has a width and height value of zero.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00004E44 File Offset: 0x00004244
		[XmlIgnore]
		[Browsable(false)]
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

		/// <summary>Initializes a new <see cref="T:Leadtools.LeadSize" /> structure object with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="width">
		///       Specifies the width of the <see cref="T:Leadtools.LeadSize" />.
		///       </param>
		/// <param name="height">
		///       Specifies the height of the <see cref="T:Leadtools.LeadSize" />.
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006F1 RID: 1777 RVA: 0x00004EB0 File Offset: 0x000042B0
		public LeadSize(int width, int height)
		{
			this.a = width;
			this.b = height;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00004E6C File Offset: 0x0000426C
		internal unsafe LeadSize(tagSIZE value)
		{
			this.a = value;
			this.b = *(ref value + 4);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00004E6C File Offset: 0x0000426C
		internal unsafe void FromUnmanaged(tagSIZE value)
		{
			this.a = value;
			this.b = *(ref value + 4);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00004E90 File Offset: 0x00004290
		internal unsafe void ToUnmanaged(tagSIZE* value)
		{
			*value = this.a;
			*(value + 4L) = this.b;
		}

		/// <summary>Gets or sets a value that represents the width for this <see cref="T:Leadtools.LeadSize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Value that indicates the width of the size.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00004ECC File Offset: 0x000042CC
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00004EE0 File Offset: 0x000042E0
		[DataMember(Name = "width", IsRequired = true, Order = 0)]
		public int Width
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

		/// <summary>Gets or sets a value that represents the height for this <see cref="T:Leadtools.LeadSize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Value that indicates the height of the size.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00004EF4 File Offset: 0x000042F4
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00004F08 File Offset: 0x00004308
		[DataMember(Name = "height", IsRequired = true, Order = 1)]
		public int Height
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

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadSize" /> contains the same width and height as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadSize" /> to be used in the comparison.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadSize" /> to be used in the comparison.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadSize" /> have the same width and height; otherwise, <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006F9 RID: 1785 RVA: 0x00004F1C File Offset: 0x0000431C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadSize left, LeadSize right)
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

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadSize" /> does not contain the same width and height as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadSize" /> to be used in the comparison.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadSize" /> to be used in the comparison.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadSize" /> do not have the same width and height; otherwise, <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		/// <docaddon>yes</docaddon>
		// Token: 0x060006FA RID: 1786 RVA: 0x00004F54 File Offset: 0x00004354
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadSize left, LeadSize right)
		{
			LeadSize leadSize = right;
			LeadSize leadSize2 = left;
			int num;
			if (leadSize2.a == leadSize.a && leadSize2.b == leadSize.b)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (((byte)num == 0) ? 1 : 0) != 0;
		}

		/// <summary>Specifies whether two <see cref="T:Leadtools.LeadSize" /> contain the same coordinates. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="size1">
		///       The first <see cref="T:Leadtools.LeadSize" /> object to use in the comparison.
		///       </param>
		/// <param name="size2">
		///       The second <see cref="T:Leadtools.LeadSize" /> object to use in the comparison.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadSize" /> objects have the same coordinates; otherwise, it is <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006FB RID: 1787 RVA: 0x00004F1C File Offset: 0x0000431C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadSize size1, LeadSize size2)
		{
			int num;
			if (size1.a == size2.a && size1.b == size2.b)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadSize" /> contains the same width and height as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="obj">
		///       The object to be used in the comparison with the current object.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the <paramref name="obj" /> has the same width and height as this <see cref="T:Leadtools.LeadSize" />; otherwise, <strong>false</strong>.</returns>
		/// <remarks>
		///   <para>For more information refer to <see cref="M:System.Object.Equals(System.Object)" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x060006FC RID: 1788 RVA: 0x00004F94 File Offset: 0x00004394
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadSize))
			{
				LeadSize leadSize = (LeadSize)obj;
				int num;
				if (leadSize.a == this.a && leadSize.b == this.b)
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

		/// <summary>Returns a hash code for this <see cref="T:Leadtools.LeadSize" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>For information about this method, see <see cref="M:System.Object.GetHashCode" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x060006FD RID: 1789 RVA: 0x00004FEC File Offset: 0x000043EC
		public sealed override int GetHashCode()
		{
			return this.b ^ this.a;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.LeadSize" /> object with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="width">
		///       Specifies the width of the <see cref="T:Leadtools.LeadSize" />. Must be a value greater than or equal to 0.
		///       </param>
		/// <param name="height">
		///       Specifies the height of the <see cref="T:Leadtools.LeadSize" />. Must be a value greater than or equal to 0.
		///       </param>
		/// <returns>A <see cref="T:Leadtools.LeadSize" /> object with <see cref="P:Leadtools.LeadSize.Width" /> set to <paramref name="width" /> and <see cref="P:Leadtools.LeadSize.Height" /> set to <paramref name="height" />.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006FE RID: 1790 RVA: 0x00005008 File Offset: 0x00004408
		public static LeadSize Create(int width, int height)
		{
			LeadSize result;
			result.a = width;
			result.b = height;
			return result;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00005028 File Offset: 0x00004428
		public static LeadSize Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			int num = Convert.ToInt32(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			LeadSize result;
			result.a = Convert.ToInt32(value, invariantEnglishUS);
			result.b = num;
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000050A8 File Offset: 0x000044A8
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00005090 File Offset: 0x00004490
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		/// <summary>Converts this <see cref="T:Leadtools.LeadSize" /> to a human-readable string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000702 RID: 1794 RVA: 0x00005078 File Offset: 0x00004478
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000050C0 File Offset: 0x000044C0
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

		// Token: 0x06000704 RID: 1796 RVA: 0x000280B4 File Offset: 0x000274B4
		public LeadSizeD ToLeadSizeD()
		{
			LeadSizeD result = new LeadSizeD((double)this.a, (double)this.b);
			return result;
		}

		// Token: 0x0400080B RID: 2059
		private int a;

		// Token: 0x0400080C RID: 2060
		private int b;
	}
}
