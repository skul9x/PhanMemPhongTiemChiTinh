using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000128 RID: 296
	[Guid("10040906-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(JobStepClass))]
	[ComImport]
	public interface JobStep : _JobStep
	{
	}
}
