using System;

namespace Leadtools
{
	/// <summary>Callback to use when new <see cref="T:Leadtools.RasterImage" /> objects are crated by LEADTOOLS. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <param name="data">Parameters used when creating the <see cref="T:Leadtools.RasterImage" /> object.</param>
	/// <returns>
	///   <see cref="T:Leadtools.RasterExceptionCode">RasterExceptionCode.Success</see> to continue creating the <see cref="T:Leadtools.RasterImage" /> object,
	///       any other value will cause the toolkit to throw <see cref="T:Leadtools.RasterException" /> with code equals to this <see cref="T:Leadtools.RasterExceptionCode" />.</returns>
	/// <remarks>
	///   <para>For more information, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see> and
	///       <see cref="T:Leadtools.RasterImageAllocateData" />.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
	// Token: 0x0200021C RID: 540
	// (Invoke) Token: 0x060005D3 RID: 1491
	public delegate RasterExceptionCode RasterImageAllocateCallback(RasterImageAllocateData data);
}
