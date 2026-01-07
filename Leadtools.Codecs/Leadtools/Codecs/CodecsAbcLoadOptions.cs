using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading ABC images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsAbcLoadOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.abc")
	///
	///    ' enable fast load of ABC
	///    codecs.Options.Abc.Load.FastLoad = True
	///
	///    ' Load the image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsAbcLoadOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.abc");
	///
	///    // enable fast load of ABC
	///    codecs.Options.Abc.Load.FastLoad = true;
	///
	///    // Load the image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200023C RID: 572
	public class CodecsAbcLoadOptions
	{
		// Token: 0x060007C5 RID: 1989 RVA: 0x000174F0 File Offset: 0x000168F0
		internal CodecsAbcLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsAbcLoadOptions()
		{
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001743C File Offset: 0x0001683C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 8388608) == 8388608) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Abc.Load.FastLoad", (byte)num != 0);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00017478 File Offset: 0x00016878
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 8388608) == 8388608) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Abc.Load.FastLoad", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag)
			{
				num2 |= 8388608U;
			}
			else
			{
				num2 &= 4286578687U;
			}
			*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num2;
		}

		/// <summary>Enables or disables fast loading algorithm for loading ABC images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to enable fast loading algorithm; otherwise, false.</value>
		/// <remarks>
		///       Enabling <see cref="P:Leadtools.Codecs.CodecsAbcLoadOptions.FastLoad" /> will result in faster image loads but less image details.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcLoadOptions" />.</example>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00017368 File Offset: 0x00016768
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x00017398 File Offset: 0x00016798
		public unsafe bool FastLoad
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 8388608) == 8388608) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 8388608U;
				}
				else
				{
					num &= 4286578687U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x0400082B RID: 2091
		private CodecsOptions _owner;
	}
}
