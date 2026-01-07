using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Flags for the <see cref="P:Leadtools.ImageProcessing.CombineFastCommand.Flags">CombineFastCommand.Flags</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>These flags are divided into four groupings: source (SRC) flags, destination
	///           (DST) flags, operation (OP) flags, and resulting image (RES) flags. The flags apply
	///           only to the defined rectangles (not necessarily the whole image). The flags are
	///           applied in the following order:</para>
	///   <list type="number">
	///     <item>Operations on the source and destination rectangles are applied. These
	///               are implemented at the same time.</item>
	///     <item>Combining operations are performed.</item>
	///     <item>Operations on the resulting rectangle are applied.</item>
	///   </list>
	///   <para>
	///               You can use a bitwise OR (|) to specify one flag from each group. 
	///               <list type="table"><item><term><b>Group</b></term><description><b>Flags</b></description></item><item><term>Flags that define treatment of the source rectangle</term><description>None, SourceNot, Source0, Source1</description></item><item><term>Flags that define treatment of the destination rectangle</term><description>DestinationNot, Destination0, Destination1</description></item><item><term>Flags that define the operation to use when combining the
	///                       data</term><description>OperationOr, OperationXor, OperationAdd,
	///                       OperationSubtractSource, OperationSubtractDestination,
	///                       OperationMultiply, OperationDivideSource, OperationDivideDestination,
	///                       OperationAverage, OperationMinimum, OperationMaximum</description></item><item><term>Flags that define treatment of the resulting image
	///                       rectangle</term><description>ResultNot, Result0, Result1, SourceCopy</description></item></list></para>
	///   <para>
	///               For more options use <see cref="T:Leadtools.ImageProcessing.Effects.CombineCommand" />.
	///           </para>
	/// </remarks>
	/// <noexample />
	// Token: 0x020002B8 RID: 696
	[Flags]
	public enum CombineFastCommandFlags
	{
		/// <summary>
		///       Change all bits to 1.
		///       Part of the group of flags that define treatment of the destination rectangle.
		///       </summary>
		// Token: 0x04000B0D RID: 2829
		Destination1 = 48,
		/// <summary>
		///       No change.
		///       Part of the group of flags that define treatment of the source rectangle.
		///       </summary>
		// Token: 0x04000B0E RID: 2830
		None = 0,
		/// <summary>
		///       Copies the source image to the destination image.
		///       </summary>
		// Token: 0x04000B0F RID: 2831
		SourceCopy = 288,
		/// <summary>
		///       Change all bits to 1.
		///       Part of the group of flags that define treatment of the resulting image rectangle.
		///       </summary>
		// Token: 0x04000B10 RID: 2832
		Result1 = 12288,
		/// <summary>
		///       Change all bits to 0.
		///       Part of the group of flags that define treatment of the resulting image rectangle.
		///       </summary>
		// Token: 0x04000B11 RID: 2833
		Result0 = 8192,
		/// <summary>
		///       Invert the color, resulting in its complement.
		///       Part of the group of flags that define treatment of the resulting image rectangle.
		///       </summary>
		// Token: 0x04000B12 RID: 2834
		ResultNot = 4096,
		/// <summary>
		///       Use the greater of the two values.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B13 RID: 2835
		OperationMaximum = 2816,
		/// <summary>
		///       Use the lesser of the two values.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B14 RID: 2836
		OperationMinimum = 2560,
		/// <summary>
		///       Use the average of the two values.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B15 RID: 2837
		OperationAverage = 2304,
		/// <summary>
		///       Divide the source by the destination. If dest &gt; 0, then the result is calculated as follows: <c>result = min( (source / dest) * 255, 255 )</c>.
		///       Otherwise, if <c>dest = 0</c>, then <c>result = 255</c>.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B16 RID: 2838
		OperationDivideDestination = 2048,
		/// <summary>
		///       Divide the destination by the source. If source &gt; 0, then the result is calculated as follows: <c>result = min( (dest / source) * 255, 255 )</c>. Otherwise, if <c>source = 0</c>, then <c>result = 255</c>.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B17 RID: 2839
		OperationDivideSource = 1792,
		/// <summary>
		///       Multiply the byte values, allowing a maximum of 255. The result is calculated as follows: <c>result = (source * dest) / 255</c>.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B18 RID: 2840
		OperationMultiply = 1536,
		/// <summary>
		///       Subtract the destination from the source, allowing a minimum of 0.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B19 RID: 2841
		OperationSubtractDestination = 1280,
		/// <summary>
		///       Subtract the source from the destination, allowing a minimum of 0.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B1A RID: 2842
		OperationSubtractSource = 1024,
		/// <summary>
		///       Add the byte values, allowing a maximum of 255.
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B1B RID: 2843
		OperationAdd = 768,
		/// <summary>
		///       Combine each set of bytes using a bitwise exclusive OR (^).
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B1C RID: 2844
		OperationXor = 512,
		/// <summary>
		///       Combine each set of bytes using a bitwise OR ( | ).
		///       Part of the group of flags that define the operation to use when combining the data.
		///       </summary>
		// Token: 0x04000B1D RID: 2845
		OperationOr = 256,
		/// <summary>
		///       Change all bits to 0.
		///       Part of the group of flags that define treatment of the destination rectangle.
		///       </summary>
		// Token: 0x04000B1E RID: 2846
		Destination0 = 32,
		/// <summary>
		///       Invert the color, resulting in its complement.
		///       Part of the group of flags that define treatment of the destination rectangle.
		///       </summary>
		// Token: 0x04000B1F RID: 2847
		DestinationNot = 16,
		/// <summary>
		///       Change all bits to 0.
		///       Part of the group of flags that define treatment of the source rectangle.
		///       </summary>
		// Token: 0x04000B20 RID: 2848
		Source0 = 2,
		/// <summary>
		///       Invert the color, resulting in its complement.
		///       Part of the group of flags that define treatment of the source rectangle.
		///       </summary>
		// Token: 0x04000B21 RID: 2849
		SourceNot = 1,
		/// <summary>
		///       Change all bits to 1.
		///       Part of the group of flags that define treatment of the source rectangle.
		///       </summary>
		// Token: 0x04000B22 RID: 2850
		Source1 = 3
	}
}
