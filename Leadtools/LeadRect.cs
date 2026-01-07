using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Stores four integer numbers that represent the coordinates and size of a rectangle (X, Y, Width, and Height). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Various parts of the LEADTOOLS toolkit require a structure that represents a rectangle with location and size values.
	///       Although the .NET framework contains many structures that can be used for this such as <strong>System.Drawing.Rectangle</strong> and <strong>System.Windows.Rect</strong> they
	///       are tied to a specific platform (GDI+ and WPF/Silverlight in the previous case).</para>
	///   <para>The <see cref="T:Leadtools.LeadRect" /> structure specifies a platform independent representation of a rectangle. If required, you can convert <see cref="T:Leadtools.LeadRect" />
	///       to a platform independent rectangle.</para>
	///   <para>To convert a GDI+ System.Drawing.Rectangle (source) to LeadRect, use the following code:</para>
	///   <para>
	///     <c>LeadRect dest = new LeadRect(source.X, source.Y, source.Width, source.Height)</c>
	///   </para>
	///   <para>To convert a LeadRect (source) to GDI+ System.Drawing.Rectangle, use the following code:</para>
	///   <para>
	///     <c>System.Drawing.Rectangle dest = new System.Drawing.Rectangle(source.X, source.Y, source.Width, source.Height)</c>
	///   </para>
	///   <para>To convert a WPF System.Windows.Rect (source) to LeadRect, use the following code:</para>
	///   <para>
	///     <c>LeadRect dest = new LeadRect((int)source.X, (int)source.Y, (int)source.Width, (int)source.Height)</c>
	///   </para>
	///   <para>To convert a LeadRect (source) to WPF System.Windows.Rect, use the following code:</para>
	///   <para>
	///     <c>System.Windows.Rect dest = new System.Windows.Rect(source.X, source.Y, source.Width, source.Height)</c>
	///   </para>
	/// </remarks>
	/// <noexample />
	// Token: 0x0200025B RID: 603
	[DataContract(Name = "LeadRect")]
	[TypeConverter(typeof(LeadRectConverter))]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LeadRect : IFormattable
	{
		/// <summary>Represents a new instance of the <see cref="T:Leadtools.LeadRect" /> with uninitialized members. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of the <see cref="T:Leadtools.LeadRect" /> with uninitialized members.
		///       </value>
		/// <remarks>
		///   <para>An uninitialized <see cref="T:Leadtools.LeadRect" /> contains values of <see cref="P:Leadtools.LeadRect.X" />, <see cref="P:Leadtools.LeadRect.Y" />, <see cref="P:Leadtools.LeadRect.Width" /> and <see cref="P:Leadtools.LeadRect.Height" /> of zero.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000051C8 File Offset: 0x000045C8
		public static LeadRect Empty
		{
			get
			{
				LeadRect result;
				result.a = 0;
				result.b = 0;
				result.c = 0;
				result.d = 0;
				return result;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:Leadtools.LeadRect" /> structure is empty. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if this <see cref="T:Leadtools.LeadRect" /> structure is empty; <strong>false</strong>, otherwise.</value>
		/// <remarks>
		///   <para>An uninitialized <see cref="T:Leadtools.LeadRect" /> contains values of <see cref="P:Leadtools.LeadRect.X" />, <see cref="P:Leadtools.LeadRect.Y" />, <see cref="P:Leadtools.LeadRect.Width" /> and <see cref="P:Leadtools.LeadRect.Height" /> of zero.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x000051F8 File Offset: 0x000045F8
		[Browsable(false)]
		[XmlIgnore]
		public bool IsEmpty
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				int num;
				if (this.a == 0 && this.b == 0 && this.c == 0 && this.d == 0)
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

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadRect" /> class with the specified location and size. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="location">
		///       The coordinates of the upper-left corner of the rectangle.
		///       </param>
		/// <param name="size">
		///       The width and height of the rectangle.
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600070C RID: 1804 RVA: 0x000054DC File Offset: 0x000048DC
		public LeadRect(LeadPoint location, LeadSize size)
		{
			this.a = location.X;
			this.b = location.Y;
			this.c = location.X + size.Width;
			this.d = location.Y + size.Height;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadRect" /> structure with the specified location and size <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The x-coordinate of the upper-left corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="top">
		///       The y-coordinate of the upper-left corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="width">
		///       The width of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="height">
		///       The height of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600070D RID: 1805 RVA: 0x000052A0 File Offset: 0x000046A0
		public LeadRect(int left, int top, int width, int height)
		{
			this.a = left;
			this.b = top;
			this.c = left + width;
			this.d = top + height;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00005230 File Offset: 0x00004630
		internal unsafe LeadRect(tagRECT value)
		{
			this.a = value;
			this.b = *(ref value + 4);
			this.c = *(ref value + 8);
			this.d = *(ref value + 12);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00005230 File Offset: 0x00004630
		internal unsafe void FromUnmanaged(tagRECT value)
		{
			this.a = value;
			this.b = *(ref value + 4);
			this.c = *(ref value + 8);
			this.d = *(ref value + 12);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00005268 File Offset: 0x00004668
		internal unsafe void ToUnmanaged(tagRECT* value)
		{
			*value = this.a;
			*(value + 4L) = this.b;
			*(value + 8L) = this.c;
			*(value + 12L) = this.d;
		}

		/// <summary>Returns a <see cref="T:Leadtools.LeadRect" /> structure with the specified edge locations. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The x-coordinate of the upper-left corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="top">
		///       The y-coordinate of the upper-left corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="right">
		///       The x-coordinate of the lower-right corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <param name="bottom">
		///       The y-coordinate of the lower-right corner of the <see cref="T:Leadtools.LeadRect" />. 
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000711 RID: 1809 RVA: 0x000052D0 File Offset: 0x000046D0
		public static LeadRect FromLTRB(int left, int top, int right, int bottom)
		{
			LeadRect result;
			result.a = left;
			result.b = top;
			result.c = right;
			result.d = bottom;
			return result;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00005318 File Offset: 0x00004718
		public void Normalize()
		{
			int num = this.a;
			int num2 = this.c;
			if (num > num2 || this.b > this.d)
			{
				int num3 = (num < num2) ? num : num2;
				int num4 = this.b;
				int num5 = this.d;
				int num6 = (num4 < num5) ? num4 : num5;
				int num7 = (num > num2) ? num : num2;
				int num8 = (num4 > num5) ? num4 : num5;
				this.a = num3;
				this.b = num6;
				this.c = num7;
				this.d = num8;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00005300 File Offset: 0x00004700
		public static LeadRect Normalize(LeadRect rect)
		{
			LeadRect result = rect;
			result.Normalize();
			return result;
		}

		/// <summary>Gets or sets the x-coordinate of the upper-left corner of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The x-coordinate of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0000539C File Offset: 0x0000479C
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x000053B0 File Offset: 0x000047B0
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		public int X
		{
			get
			{
				return this.a;
			}
			set
			{
				int num = this.c - this.a;
				this.a = value;
				this.c = num + value;
			}
		}

		/// <summary>Gets or sets the y-coordinate of the upper-left corner of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The y-coordinate of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0000542C File Offset: 0x0000482C
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00005440 File Offset: 0x00004840
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		public int Y
		{
			get
			{
				return this.b;
			}
			set
			{
				int num = this.d - this.b;
				this.b = value;
				this.d = num + value;
			}
		}

		/// <summary>Gets the x-coordinate of the upper-right corner of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The right edge of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <remarks>
		///   <para>The upper-right corner is the sum of the <see cref="P:Leadtools.LeadRect.X" /> and the <see cref="P:Leadtools.LeadRect.Width" /> property values of this <see cref="T:Leadtools.LeadRect" /> structure.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x000053DC File Offset: 0x000047DC
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x000053F0 File Offset: 0x000047F0
		[Browsable(false)]
		[XmlIgnore]
		public int Right
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>Gets the y-coordinate of the lower-right corner of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The bottom edge of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <remarks>
		///   <para>The lower-right corner is the sum of the <see cref="P:Leadtools.LeadRect.Y" /> and the <see cref="P:Leadtools.LeadRect.Height" /> property values of this <see cref="T:Leadtools.LeadRect" /> structure.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00005404 File Offset: 0x00004804
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00005418 File Offset: 0x00004818
		[XmlIgnore]
		[Browsable(false)]
		public int Bottom
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>Gets the x-coordinate of the left edge of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The left edge of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0000539C File Offset: 0x0000479C
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x000053B0 File Offset: 0x000047B0
		[XmlIgnore]
		[Browsable(false)]
		public int Left
		{
			get
			{
				return this.a;
			}
			set
			{
				int num = this.c - this.a;
				this.a = value;
				this.c = num + value;
			}
		}

		/// <summary>Gets the y-coordinate of the top edge of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The top edge of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		/// <docaddon>yes</docaddon>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0000542C File Offset: 0x0000482C
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00005440 File Offset: 0x00004840
		[Browsable(false)]
		[XmlIgnore]
		public int Top
		{
			get
			{
				return this.b;
			}
			set
			{
				int num = this.d - this.b;
				this.b = value;
				this.d = num + value;
			}
		}

		/// <summary>Gets or sets the width of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Value that indicates the width of the rectangle.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0000546C File Offset: 0x0000486C
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00005488 File Offset: 0x00004888
		[DataMember(Name = "width", IsRequired = true, Order = 2)]
		public int Width
		{
			get
			{
				return this.c - this.a;
			}
			set
			{
				this.c = this.a + value;
			}
		}

		/// <summary>Gets or sets the height of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Value that indicates the height of the rectangle.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x000054A4 File Offset: 0x000048A4
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x000054C0 File Offset: 0x000048C0
		[DataMember(Name = "height", IsRequired = true, Order = 3)]
		public int Height
		{
			get
			{
				return this.d - this.b;
			}
			set
			{
				this.d = this.b + value;
			}
		}

		/// <summary>Gets or sets the coordinates of the upper-left corner of this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The upper-left corner coordinates of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00005530 File Offset: 0x00004930
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00005554 File Offset: 0x00004954
		[Browsable(false)]
		[XmlIgnore]
		public LeadPoint Location
		{
			get
			{
				LeadPoint result = new LeadPoint(this.a, this.b);
				return result;
			}
			set
			{
				int num = this.c - this.a;
				int x = value.X;
				this.a = x;
				this.c = x + num;
				int num2 = this.d - this.b;
				int y = value.Y;
				this.b = y;
				this.d = y + num2;
			}
		}

		/// <summary>Gets or sets the size of this <see cref="T:Leadtools.LeadRect" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The width and height of this <see cref="T:Leadtools.LeadRect" />.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x000055B0 File Offset: 0x000049B0
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x000055E0 File Offset: 0x000049E0
		[XmlIgnore]
		[Browsable(false)]
		public LeadSize Size
		{
			get
			{
				LeadSize result = new LeadSize(this.c - this.a, this.d - this.b);
				return result;
			}
			set
			{
				this.c = value.Width + this.a;
				this.d = value.Height + this.b;
			}
		}

		/// <summary>Determines whether the specified object equals this <see cref="T:Leadtools.LeadRect" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="obj">
		///       The <see cref="T:System.Object" /> to test.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadRect" /> have the same location and size; <strong>false</strong>, otherwise.</returns>
		/// <remarks>
		///   <para>For more information refer to <see cref="M:System.Object.Equals(System.Object)" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000728 RID: 1832 RVA: 0x00005618 File Offset: 0x00004A18
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadRect))
			{
				LeadRect leadRect = (LeadRect)obj;
				int num = this.a;
				int num2 = leadRect.a;
				int num5;
				if (num2 == num)
				{
					int num3 = this.b;
					int num4 = leadRect.b;
					if (num4 == num3 && leadRect.c - num2 == this.c - num && leadRect.d - num4 == this.d - num3)
					{
						num5 = 1;
						goto IL_7A;
					}
				}
				num5 = 0;
				IL_7A:
				return (byte)num5 != 0;
			}
			return false;
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadRect" /> contains the same location and size as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadRect" /> on the left side of the comparison operator.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadRect" /> on the right side of the comparison operator.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadRect" /> have the same location and size; <strong>false</strong>, otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000729 RID: 1833 RVA: 0x000056A4 File Offset: 0x00004AA4
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadRect left, LeadRect right)
		{
			int num = left.a;
			int num2 = right.a;
			int num5;
			if (num == num2)
			{
				int num3 = left.b;
				int num4 = right.b;
				if (num3 == num4 && left.c - num == right.c - num2 && left.d - num3 == right.d - num4)
				{
					num5 = 1;
					goto IL_59;
				}
			}
			num5 = 0;
			IL_59:
			return (byte)num5 != 0;
		}

		/// <summary>Specifies whether this <see cref="T:Leadtools.LeadRect" /> does not contain the same location and size as the specified object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="left">
		///       The first <see cref="T:Leadtools.LeadRect" /> on the left side of the comparison operator.
		///       </param>
		/// <param name="right">
		///       The second <see cref="T:Leadtools.LeadRect" /> on the right side of the comparison operator.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.LeadRect" /> do not have the same location and size; <strong>false</strong>, otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600072A RID: 1834 RVA: 0x0000570C File Offset: 0x00004B0C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadRect left, LeadRect right)
		{
			return ((!(left == right)) ? 1 : 0) != 0;
		}

		/// <summary>Determines if the rectangular region represented by <i>rect</i> is entirely contained within this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">The <see cref="T:Leadtools.LeadRect" /> structure to be tested.</param>
		/// <returns>This method returns <strong>true</strong> if the rectangular region represented by <i>rect</i> is entirely contained within the rectangular region represented by this <see cref="T:Leadtools.LeadRect" />; otherwise <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600072B RID: 1835 RVA: 0x00005784 File Offset: 0x00004B84
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Contains(LeadRect rect)
		{
			int num;
			if (this.a <= rect.a && rect.c <= this.c && this.b <= rect.b && rect.d <= this.d)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Determines if the specified point is contained within this <see cref="T:Leadtools.LeadPoint" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="pt">The <see cref="T:Leadtools.LeadPoint" /> structure to be tested.</param>
		/// <returns>This method returns <strong>true</strong> if the point represented by the <i>pt</i> parameter is contained within this <see cref="T:Leadtools.LeadPoint" /> structure; otherwise <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600072C RID: 1836 RVA: 0x00005760 File Offset: 0x00004B60
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Contains(LeadPoint pt)
		{
			return this.Contains(pt.X, pt.Y);
		}

		/// <summary>Determines whether the specified point is contained within this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="x">
		///       The x-coordinate of the point to test.
		///       </param>
		/// <param name="y">
		///       The y-coordinate of the point to test.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the specified point is contained within this <see cref="T:Leadtools.LeadRect" />; <strong>false</strong>, otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600072D RID: 1837 RVA: 0x00005724 File Offset: 0x00004B24
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Contains(int x, int y)
		{
			int num;
			if (this.a <= x && x < this.c && this.b <= y && y < this.d)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Returns the hash code for this <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>For information about this method, see <see cref="M:System.Object.GetHashCode" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x0600072E RID: 1838 RVA: 0x000057D8 File Offset: 0x00004BD8
		public sealed override int GetHashCode()
		{
			int num = this.a;
			int num2 = this.c - num;
			int num3 = this.b;
			int num4 = this.d - num3;
			return (num4 * 128 | num4 >> 25) ^ (num2 * 67108864 | num2 >> 6) ^ (num3 >> 19 | num3 << 13) ^ num;
		}

		/// <summary>Creates and returns an inflated copy of the specified <see cref="T:Leadtools.LeadRect" /> structure. The copy is inflated by the specified amount. The original rectangle remains unmodified. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">The <see cref="T:Leadtools.LeadRect" /> to be copied.  This rectangle is not modified.</param>
		/// <param name="x">The amount to inflate the copy of the rectangle along the x-axis.</param>
		/// <param name="y">The amount to inflate the copy of the rectangle along the y-axis.</param>
		/// <returns>The inflated <see cref="T:Leadtools.LeadRect" /> structure.</returns>
		/// <remarks>
		///   <para>This method inflates this rectangle, not a copy of it. The inflation along an axis is in two directions (minus direction and plus direction). For example, if a 50 by 50 rectangle is inflated by 50 in the x-axis, the resulting rectangle will be 150 units long (the original 50, plus the 50 in the minus direction, and plus the 50 in the plus direction). The rectangle's geometric center is maintained.</para>
		///   <para>If either size.Width or size.Height is negative, the <see cref="T:Leadtools.LeadRect" /> is deflated in the corresponding direction.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x0600072F RID: 1839 RVA: 0x000058B4 File Offset: 0x00004CB4
		public static LeadRect Inflate(LeadRect rect, int x, int y)
		{
			LeadRect result = rect;
			result.Inflate(x, y);
			return result;
		}

		/// <summary>Inflates this <see cref="T:Leadtools.LeadRect" /> structure by the specified amount. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="size">The amount to inflate this rectangle.</param>
		/// <remarks>
		///   <para>This method inflates this rectangle, not a copy of it. The inflation along an axis is in two directions (minus direction and plus direction). For example, if a 50 by 50 rectangle is inflated by 50 in the x-axis, the resulting rectangle will be 150 units long (the original 50, plus the 50 in the minus direction, and plus the 50 in the plus direction). The rectangle's geometric center is maintained.</para>
		///   <para>If either size.Width or size.Height is negative, the <see cref="T:Leadtools.LeadRect" /> is deflated in the corresponding direction.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000730 RID: 1840 RVA: 0x00005890 File Offset: 0x00004C90
		public void Inflate(LeadSize size)
		{
			this.Inflate(size.Width, size.Height);
		}

		/// <summary>Inflates a <see cref="T:Leadtools.LeadRect" /> structure by the specified amount. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="width">
		///       The amount to inflate this <see cref="T:Leadtools.LeadRect" /> horizontally.
		///       </param>
		/// <param name="height">
		///       The amount to inflate this <see cref="T:Leadtools.LeadRect" /> vertically.
		///       </param>
		/// <remarks>
		///   <para>This method inflates this rectangle, not a copy of it. The inflation along an axis is in two directions (minus direction and plus direction). For example, if a 150 by 150 rectangle is inflated by 50 in the x-axis, the resulting rectangle will be 250 units long (the original 150, the 50 in the minus direction, and the 50 in the plus direction) maintaining the rectangle's geometric center.
		///       If either width or height is negative, the rectangle structure is deflated in the corresponding direction.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000731 RID: 1841 RVA: 0x0000582C File Offset: 0x00004C2C
		public void Inflate(int width, int height)
		{
			int num = this.a;
			int num2 = this.c - num;
			int num3 = num - width;
			this.a = num3;
			int num4 = this.b;
			int num5 = this.d - num4;
			int num6 = num4 - height;
			this.b = num6;
			this.c = width * 2 + num3 + num2;
			this.d = height * 2 + num6 + num5;
		}

		/// <summary>Returns an <see cref="T:Leadtools.LeadRect" /> structure that represents the intersection of two rectangles. If there is no intersection, an empty rectangle is returned. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="a">A rectangle to intersect.</param>
		/// <param name="b">A rectangle to intersect</param>
		/// <returns>A third <see cref="T:Leadtools.LeadRect" /> structure the size of which represents the overlapped area of the two specified rectangles.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000732 RID: 1842 RVA: 0x00005960 File Offset: 0x00004D60
		public static LeadRect Intersect(LeadRect a, LeadRect b)
		{
			int val = b.a;
			int num = Math.Max(a.a, val);
			int num2 = b.a;
			int num3 = num2;
			int num4 = b.c - num2;
			int num5 = a.a;
			int num6 = num5;
			int num7 = Math.Min(a.c - num5 + num6, num4 + num3);
			int val2 = b.b;
			int num8 = Math.Max(a.b, val2);
			int num9 = b.b;
			int num10 = num9;
			int num11 = b.d - num9;
			int num12 = a.b;
			int num13 = num12;
			int num14 = Math.Min(a.d - num12 + num13, num11 + num10);
			if (num7 >= num && num14 >= num8)
			{
				LeadRect result;
				result.a = num;
				result.b = num8;
				result.c = num7;
				result.d = num14;
				return result;
			}
			LeadRect result2;
			result2.a = 0;
			result2.b = 0;
			result2.c = 0;
			result2.d = 0;
			return result2;
		}

		/// <summary>Replaces this <see cref="T:Leadtools.LeadRect" /> structure with the intersection of itself and the specified <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">The rectangle to intersect.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000733 RID: 1843 RVA: 0x000058D0 File Offset: 0x00004CD0
		public void Intersect(LeadRect rect)
		{
			int num = this.b;
			int num2 = num;
			int num3 = this.a;
			int num4 = num3;
			LeadRect leadRect;
			leadRect.a = num4;
			leadRect.b = num2;
			leadRect.c = this.c + (num4 - num3);
			leadRect.d = this.d + (num2 - num);
			LeadRect leadRect2 = LeadRect.Intersect(rect, leadRect);
			this.a = leadRect2.a;
			this.b = leadRect2.b;
			this.c = leadRect2.c;
			this.d = leadRect2.d;
		}

		/// <summary>Determines if this rectangle intersects with a test rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">The rectangle to test.</param>
		/// <returns>This method returns <strong>true</strong> if there is any intersection; <strong>false</strong> otherwise.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000734 RID: 1844 RVA: 0x00005A68 File Offset: 0x00004E68
		[return: MarshalAs(UnmanagedType.U1)]
		public bool IntersectsWith(LeadRect rect)
		{
			int num;
			if (rect.a < this.c && this.a < rect.c && rect.b < this.d && this.b < rect.d)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		/// <summary>Gets a rectangle structure that contains the union of two rectangle structures. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="a">
		///       A rectangle to union.
		///       </param>
		/// <param name="b">
		///       A rectangle to union 
		///       </param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000735 RID: 1845 RVA: 0x00005ABC File Offset: 0x00004EBC
		public static LeadRect Union(LeadRect a, LeadRect b)
		{
			int val = b.a;
			int num = Math.Min(a.a, val);
			int num2 = b.a;
			int num3 = num2;
			int num4 = b.c - num2;
			int num5 = a.a;
			int num6 = num5;
			int num7 = Math.Max(a.c - num5 + num6, num4 + num3);
			int val2 = b.b;
			int num8 = Math.Min(a.b, val2);
			int num9 = b.b;
			int num10 = num9;
			int num11 = b.d - num9;
			int num12 = a.b;
			int num13 = num12;
			int num14 = a.d - num12;
			LeadRect result;
			result.a = num;
			result.b = num8;
			result.c = num7;
			result.d = Math.Max(num14 + num13, num11 + num10);
			return result;
		}

		/// <summary>Adjusts the location of this rectangle by the specified amounts. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="x">The amount to offset the location horizontally.</param>
		/// <param name="y">The amount to offset the location vertically.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000736 RID: 1846 RVA: 0x00005BB8 File Offset: 0x00004FB8
		public void Offset(int x, int y)
		{
			int num = this.a;
			int num2 = this.c - num;
			int num3 = num + x;
			this.a = num3;
			this.c = num3 + num2;
			int num4 = this.b;
			int num5 = this.d - num4;
			int num6 = num4 + y;
			this.b = num6;
			this.d = num6 + num5;
		}

		/// <summary>Adjusts the location of this rectangle by the specified amount. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="pos">The amount to offset the location.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000737 RID: 1847 RVA: 0x00005B94 File Offset: 0x00004F94
		public void Offset(LeadPoint pos)
		{
			this.Offset(pos.X, pos.Y);
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.LeadRect" /> object with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="x">
		///       Specifies the X coordinates of the <see cref="T:Leadtools.LeadRect" />.
		///       </param>
		/// <param name="y">
		///       Specifies the Y coordinates of the <see cref="T:Leadtools.LeadRect" />.
		///       </param>
		/// <param name="width">
		///       Specifies the width of the <see cref="T:Leadtools.LeadRect" />. Must be a value greater than or equal to 0.
		///       </param>
		/// <param name="height">
		///       Specifies the height of the <see cref="T:Leadtools.LeadRect" />. Must be a value greater than or equal to 0.
		///       </param>
		/// <returns>A <see cref="T:Leadtools.LeadRect" /> with <see cref="P:Leadtools.LeadRect.X" /> set to <paramref name="x" />, <see cref="P:Leadtools.LeadRect.Y" /> set to <paramref name="y" />, <see cref="P:Leadtools.LeadRect.Width" /> set to
		///       <paramref name="width" /> and <see cref="P:Leadtools.LeadRect.Height" /> set to <paramref name="height" />.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000738 RID: 1848 RVA: 0x00005C14 File Offset: 0x00005014
		public static LeadRect Create(int x, int y, int width, int height)
		{
			LeadRect result;
			result.a = x;
			result.b = y;
			result.c = x + width;
			result.d = y + height;
			return result;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00005C48 File Offset: 0x00005048
		public static LeadRect Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			int num = Convert.ToInt32(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			int num2 = Convert.ToInt32(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			int num3 = Convert.ToInt32(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			int num4 = Convert.ToInt32(value, invariantEnglishUS);
			LeadRect result;
			result.a = num4;
			result.b = num3;
			result.c = num4 + num2;
			result.d = num3 + num;
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00005CF8 File Offset: 0x000050F8
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00005CE0 File Offset: 0x000050E0
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		/// <summary>Converts this <see cref="T:Leadtools.LeadRect" /> to a human-readable string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600073C RID: 1852 RVA: 0x00005CC8 File Offset: 0x000050C8
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00005D10 File Offset: 0x00005110
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = LeadTokenizerHelper.GetNumericListSeparator(provider);
			string[] values = new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}{0}{3:",
				format,
				"}{0}{4:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				numericListSeparator,
				this.a,
				this.b,
				this.c - this.a,
				this.d - this.b
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000280D8 File Offset: 0x000274D8
		public LeadRectD ToLeadRectD()
		{
			return LeadRectD.FromLTRB((double)this.a, (double)this.b, (double)this.c, (double)this.d);
		}

		// Token: 0x0400080D RID: 2061
		private int a;

		// Token: 0x0400080E RID: 2062
		private int b;

		// Token: 0x0400080F RID: 2063
		private int c;

		// Token: 0x04000810 RID: 2064
		private int d;
	}
}
