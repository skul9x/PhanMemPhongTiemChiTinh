using System;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Animates an image that has time-based frames. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>To load and play an animated file, such as GIF, you can load the frames into a <see cref="T:Leadtools.RasterImage" /> object from the file, then
	///       play the list to a target image in a loop that displays each change in the target image. You can also create an animation sequence from
	///       scratch and save the images to create an animated GIF file.</para>
	///   <para>The following is an outline of possible steps:
	///       <list type="number"><item><description>
	///         Load a multi-frame image using <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.Uri,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32)" /></description></item><item><description>
	///         Use the <see cref="T:Leadtools.RasterImage" /> constructor to create a target image that is the size of the images in the multi-frame image
	///         </description></item><item><description>
	///         Use the <see cref="T:Leadtools.RasterImageAnimator" /> class to create an animation playback that references multi-frame image and the target image
	///         </description></item><item><description>
	///         In a loop that processes each frame in the multi-frame image, do the following:
	///         <list type="number"><item><description>
	///            Use <see cref="M:Leadtools.RasterImageAnimator.Process">RasterImageAnimator.Process</see> to process the current state and get the next state of the animation
	///            </description></item><item><description>
	///            Use <see cref="M:Leadtools.RasterImageAnimator.GetUpdateRectangle(System.Boolean)">RasterImageAnimator.GetUpdateRectangle</see> to get the update rectangle (the portion of the
	///            target image that has changed)
	///            </description></item><item><description>
	///            Use <see cref="M:Leadtools.Drawing.RasterImagePainter.Paint(Leadtools.RasterImage,System.IntPtr,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.Drawing.RasterPaintProperties)">RasterImagePainter.Paint</see> to paint the changed portion of the image. To paint only the changed portion, use the update
	///            rectangle as the source clipping rectangle.
	///            </description></item></list></description></item></list></para>
	///   <para>The animation loop can have a number of states, and you should only paint the changes in an appropriate state (for example, when the next state is
	///       <see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.PostRender</see>. For a list of possible states, refer to <see cref="T:Leadtools.RasterImageAnimatorState" />.</para>
	///   <para>The <see cref="P:Leadtools.RasterImage.AnimationDisposalMethod">RasterImage.AnimationDisposalMethod</see> property in the target <see cref="T:Leadtools.RasterImage" /> determines what
	///       happens to the image in the playback loop after rendering and after any wait state, when the next state is <see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.PostDispose</see>.
	///       The options are as follows: keep the image as it is, restore the background, or restore the previous image. (Restoring the background is a common option for animation.)</para>
	///   <para>The animation loop goes continuously through the list of frames. If you want to stop at the end of the list, you can exit the loop when the next state is
	///       <see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.End</see>.</para>
	///   <para>The <see cref="T:Leadtools.RasterImageAnimator" /> class also implements the <see cref="T:System.IDisposable" /> interface, it is recommended that you
	///       follow the standard .NET dispose pattern when using the <see cref="T:Leadtools.RasterImageAnimator" /> class.  For more information, refer to
	///       <see cref="T:System.IDisposable" />.</para>
	/// </remarks>
	/// <example>
	///   <para>
	///     <para>This example will load an animated GIF file and paint on the surface of the given Panel.</para>
	///   </para>
	///   <code lang="VB">      Sub RasterImageAnimatorExample(ByVal panel As Panel)
	///    ' Initialize the RasterCodecs object
	///    Dim codecs As New RasterCodecs()
	///    ' Load the animated GIF file
	///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif")
	///    Dim animatedImage As RasterImage = codecs.Load(fileName)
	///
	///    ' Create the target image, we want it to be in the animated image size
	///    Dim targetImage As New RasterImage( _
	///       RasterMemoryFlags.Conventional, _
	///       animatedImage.AnimationGlobalSize.Width, _
	///       animatedImage.AnimationGlobalSize.Height, _
	///       animatedImage.BitsPerPixel, _
	///       animatedImage.Order, _
	///       animatedImage.ViewPerspective, _
	///       Nothing, _
	///       IntPtr.Zero, _
	///       0)
	///
	///    ' Copy the palette from the animated image to this newly created image
	///    animatedImage.CopyPaletteTo(targetImage)
	///
	///    ' Create the RasterImageAnimator object
	///    Dim animator As New RasterImageAnimator(targetImage, animatedImage)
	///
	///    ' Animate it
	///
	///    ' Use GDI+ paint engine to support transparent colors
	///    Dim props As RasterPaintProperties = RasterPaintProperties.Default
	///    props.PaintEngine = RasterPaintEngine.GdiPlus
	///
	///    Dim g As Graphics = panel.CreateGraphics()
	///
	///    Dim state As RasterImageAnimatorState
	///    Do
	///       Dim srcRect As New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
	///       Dim updateRect As LeadRect
	///       Dim destRect As LeadRect
	///
	///       state = animator.Process()
	///
	///       Select Case (state)
	///          Case RasterImageAnimatorState.WaitDelay, _
	///             RasterImageAnimatorState.WaitInputDelay, _
	///             RasterImageAnimatorState.Render
	///             ' Continue processing
	///
	///          Case RasterImageAnimatorState.WaitInput
	///             ' In case the animated image has the "wait for user input" flags,
	///             ' cancel the waiting
	///             animator.CancelWait()
	///
	///          Case RasterImageAnimatorState.PostClear, _
	///             RasterImageAnimatorState.PostRender
	///             ' Get the area in the target image that has changed
	///             updateRect = animator.GetUpdateRectangle(True)
	///
	///             ' Paint it
	///             destRect = New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
	///
	///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props)
	///       End Select
	///    Loop While (state &lt;&gt; RasterImageAnimatorState.End)
	///
	///    g.Dispose()
	///
	///    animator.Dispose()
	///
	///    targetImage.Dispose()
	///    animatedImage.Dispose()
	///
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">       public void RasterImageAnimatorExample(Panel panel)
	/// {
	///    // Initialize the RasterCodecs object
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    // Load the animated GIF file
	///    string fileName =Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif");
	///    RasterImage animatedImage = codecs.Load(fileName);
	///
	///    // Create the target image, we want it to be in the animated image size
	///    RasterImage targetImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       animatedImage.AnimationGlobalSize.Width,
	///       animatedImage.AnimationGlobalSize.Height,
	///       animatedImage.BitsPerPixel,
	///       animatedImage.Order,
	///       animatedImage.ViewPerspective,
	///       null,
	///       IntPtr.Zero,
	///       0);
	///
	///    // Copy the palette from the animated image to this newly created image
	///    animatedImage.CopyPaletteTo(targetImage);
	///
	///    // Create the RasterImageAnimator object
	///    RasterImageAnimator animator = new RasterImageAnimator(targetImage, animatedImage);
	///
	///    // Animate it
	///
	///    // Use GDI+ paint engine to support transparent colors
	///    RasterPaintProperties props = RasterPaintProperties.Default;
	///    props.PaintEngine = RasterPaintEngine.GdiPlus;
	///
	///    Graphics g = panel.CreateGraphics();
	///
	///    RasterImageAnimatorState state;
	///    do
	///    {
	///       LeadRect srcRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
	///       LeadRect updateRect;
	///       LeadRect destRect;
	///
	///       state = animator.Process();
	///
	///       switch(state)
	///       {
	///          case RasterImageAnimatorState.WaitDelay:
	///          case RasterImageAnimatorState.WaitInputDelay:
	///          case RasterImageAnimatorState.Render:
	///             // Continue processing
	///             break;
	///
	///          case RasterImageAnimatorState.WaitInput:
	///             // In case the animated image has the "wait for user input" flags,
	///             // cancel the waiting
	///             animator.CancelWait();
	///             break;
	///
	///          case RasterImageAnimatorState.PostClear:
	///          case RasterImageAnimatorState.PostRender:
	///             // Get the area in the target image that has changed
	///             updateRect = animator.GetUpdateRectangle(true);
	///
	///             // Paint it
	///             destRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
	///
	///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props);
	///             break;
	///
	///          default:
	///             break;
	///       }
	///    }
	///    while(state != RasterImageAnimatorState.End);
	///
	///    g.Dispose();
	///
	///    animator.Dispose();
	///
	///    targetImage.Dispose();
	///    animatedImage.Dispose();
	///
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200033A RID: 826
	public class RasterImageAnimator : IDisposable
	{
		/// <summary>Constructs a new <see cref="T:Leadtools.RasterImageAnimator" /> object using the specified parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="targetImage">A <see cref="T:Leadtools.RasterImage" /> object referencing the target image.</param>
		/// <param name="animatedImage">A <see cref="T:Leadtools.RasterImage" /> object containing the frames to be played. This object must be a multi-frame image (The value of
		///       <see cref="P:Leadtools.RasterImage.AnimationGlobalLoop">RasterImage.AnimationGlobalLoop</see> must be something other than -1. You can also pass a null reference
		///       (Nothing in VisualBasic) to let the method create an empty multi-frame image.</param>
		/// <remarks>
		///   <para>
		///     <paramref name="targetImage" /> must be allocated before calling this method</para>
		///   <para>If you pass null (Nothing in VisualBasic) in the <paramref name="animatedImage" /> parameter, you can use the <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> method to add frames
		///       to the multi-frame image during the animation. This is useful if you want to play an animated file as it is being loaded. If you need to reference the multi-frame
		///       image after the animation, you can call the <see cref="M:Leadtools.RasterImageAnimator.Destroy" /> method before you dispose this <see cref="T:Leadtools.RasterImageAnimator" /> object.</para>
		///   <para>The <see cref="T:Leadtools.RasterImageAnimator" /> class also implements the <see cref="T:System.IDisposable" /> interface, it is recommended that you
		///       follow the standard .NET dispose pattern when using the <see cref="T:Leadtools.RasterImageAnimator" /> class.  For more information, refer to
		///       <see cref="T:System.IDisposable" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D81 RID: 3457 RVA: 0x0001FCBC File Offset: 0x0001F0BC
		public unsafe RasterImageAnimator(RasterImage targetImage, RasterImage animatedImage)
		{
			if (targetImage == null)
			{
				throw new ArgumentNullException("targetImage");
			}
			if (animatedImage != null && animatedImage.AnimationGlobalLoop == -1)
			{
				throw new ArgumentException("Has an AnimationGlobalLoop of -1 and is not animatable", "targetImage");
			}
			this.a = null;
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)targetImage.CurrentBitmapHandle.ToPointer();
			HBITMAPLIST__* ptr2 = null;
			if (animatedImage != null)
			{
				ptr2 = (HBITMAPLIST__*)animatedImage.BitmapList.ToPointer();
			}
			HPLAYBACK__* ptr3 = null;
			RasterException.CheckErrorCode(<Module>.L_CreatePlayback(&ptr3, ptr, ptr2));
			this.a = targetImage;
			this.a = ptr3;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000DD080 File Offset: 0x000DC480
		private RasterImageAnimator()
		{
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0001FD48 File Offset: 0x0001F148
		private unsafe void b()
		{
			this.a = null;
			HPLAYBACK__* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DestroyPlayback(ptr, null);
				this.a = null;
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0001FD78 File Offset: 0x0001F178
		private unsafe void a()
		{
			HPLAYBACK__* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DestroyPlayback(ptr, null);
				this.a = null;
			}
		}

		/// <summary>Invalidates this <see cref="T:Leadtools.RasterImageAnimator" /> object and returns the animated image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>A <see cref="T:Leadtools.RasterImage" /> object containing the multi-frame animated image.</returns>
		/// <remarks>
		///   <para>If you pass null (Nothing in VisualBasic) in the <paramref name="animatedImage" /> parameter for the <see cref="T:Leadtools.RasterImageAnimator" /> constructor, you can use
		///       the <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> method to add frames to the multi-frame image during the animation. This is useful if you want to play an animated file as it is being
		///       loaded. If you need to reference the multi-frame image after the animation, you can call the <see cref="M:Leadtools.RasterImageAnimator.Destroy" /> method before you dispose this
		///       <see cref="T:Leadtools.RasterImageAnimator" /> object.</para>
		///   <para>After you call <see cref="M:Leadtools.RasterImageAnimator.Destroy" />, this <see cref="T:Leadtools.RasterImageAnimator" /> object is invalid and you should only call the <see cref="M:Leadtools.RasterImageAnimator.Dispose" /> method
		///       afterwards.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" />.</example>
		// Token: 0x06000D85 RID: 3461 RVA: 0x0001FDA0 File Offset: 0x0001F1A0
		public unsafe RasterImage Destroy()
		{
			HBITMAPLIST__* value = null;
			RasterException.CheckErrorCode(<Module>.L_DestroyPlayback(this.a, &value));
			this.a = null;
			this.a = null;
			IntPtr bitmapList = new IntPtr((void*)value);
			return RasterImage.CreateFromBitmapList(bitmapList);
		}

		/// <summary>Appends an image to the animated multi-frame image during an animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="image">A <see cref="T:Leadtools.RasterImage" /> that contains 1 or more frames to be added to the animation.</param>
		/// <remarks>
		///   <para>If you pass null (Nothing in VisualBasic) in the <paramref name="animatedImage" /> parameter for the <see cref="T:Leadtools.RasterImageAnimator" /> constructor, you can use
		///       the <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> method to add frames to the multi-frame image during the animation. This is useful if you want to play an animated file as it is being
		///       loaded using the <a href="ms-help://Leadtools.Help/Leadtools.DotNet175/Leadtools.Codecs/Leadtools.Codecs~Leadtools.Codecs.RasterCodecs~LoadImage_EV.html">RasterCodecs.LoadImage</a> event. If you need to reference the multi-frame image after the animation, you
		///       can call the <see cref="M:Leadtools.RasterImageAnimator.Destroy" /> method before you dispose this <see cref="T:Leadtools.RasterImageAnimator" /> object.</para>
		///   <para>After you call <see cref="M:Leadtools.RasterImageAnimator.Destroy" />, this <see cref="T:Leadtools.RasterImageAnimator" /> object is invalid and you should only call the <see cref="M:Leadtools.RasterImageAnimator.Dispose" /> method
		///       afterwards.</para>
		///   <para>The <see cref="M:Leadtools.RasterImageAnimator.ValidateLines(System.Int32,System.Int32)" /> method lets you validate the lines that the animation playback engine will render to the target image</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example plays an animated GIF file as it loads the file</para>
		///   </para>
		///   <code lang="VB">      Private _animator As RasterImageAnimator
		/// Private _targetImage As RasterImage
		/// Private _graphics As Graphics
		/// Private _destRect As LeadRect
		/// Private _paintProperties As RasterPaintProperties
		/// Sub RasterImageAppendExample(ByVal panel As Panel)
		///    ' Initialize the RasterCodecs object
		///    Dim codecs As New RasterCodecs()
		///
		///    ' An animated GIF file
		///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif")
		///
		///    ' load the first frame, so we have the palette and a target image for playback
		///    _targetImage = codecs.Load(fileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///
		///    ' Create the animator
		///    _animator = New RasterImageAnimator(_targetImage, Nothing)
		///
		///    ' Setup our class members used in the event handler
		///    _graphics = panel.CreateGraphics()
		///    _destRect = LeadRect.FromLTRB(panel.ClientRectangle.Left, panel.ClientRectangle.Top, panel.ClientRectangle.Right, panel.ClientRectangle.Bottom)
		///    _paintProperties = RasterPaintProperties.Default
		///    _paintProperties.PaintEngine = RasterPaintEngine.GdiPlus
		///
		///    ' Hook to the LoadImage event and load the file
		///    AddHandler codecs.LoadImage, AddressOf codecs_LoadImage
		///    codecs.Load(fileName)
		///    RemoveHandler codecs.LoadImage, AddressOf codecs_LoadImage
		///
		///    _graphics.Dispose()
		///    _animator.Dispose()
		///    _animator = Nothing
		///
		///    _targetImage.Dispose()
		///
		///    codecs.Dispose()
		/// End Sub
		///
		/// Sub codecs_LoadImage(ByVal sender As Object, ByVal e As CodecsLoadImageEventArgs)
		///    If ((e.Flags And CodecsLoadImageFlags.FirstRow) = CodecsLoadImageFlags.FirstRow) Then
		///       _animator.Append(e.Image)
		///    End If
		///
		///    _animator.ValidateLines(e.Row, e.Lines)
		///
		///    Dim state As RasterImageAnimatorState = _animator.State
		///
		///    Do While (state &lt;&gt; RasterImageAnimatorState.End)
		///       state = _animator.Process()
		///
		///       Dim updateRect As LeadRect
		///
		///       Select Case (state)
		///          Case RasterImageAnimatorState.WaitInput
		///             _animator.CancelWait()
		///
		///          Case RasterImageAnimatorState.PostClear, _
		///             RasterImageAnimatorState.PostRender
		///             updateRect = _animator.GetUpdateRectangle(True)
		///             RasterImagePainter.Paint(_targetImage, _graphics, LeadRect.Empty, updateRect, _destRect, LeadRect.Empty, _paintProperties)
		///       End Select
		///
		///       Exit Do
		///    Loop
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      RasterImageAnimator _animator;
		/// RasterImage _targetImage;
		/// Graphics _graphics;
		/// LeadRect _destRect;
		/// RasterPaintProperties _paintProperties;
		///
		/// public void RasterImageAppendExample(Panel panel)
		/// {
		///    // Initialize the RasterCodecs object
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    // An animated GIF file
		///    string fileName = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif");
		///
		///    // load the first frame, so we have the palette and a target image for playback
		///    _targetImage = codecs.Load(fileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1);
		///
		///    // Create the animator
		///    _animator = new RasterImageAnimator(_targetImage, null);
		///
		///    // Setup our class members used in the event handler
		///    _graphics = panel.CreateGraphics();
		///    _destRect = LeadRect.FromLTRB(panel.ClientRectangle.Left, panel.ClientRectangle.Top, panel.ClientRectangle.Right, panel.ClientRectangle.Bottom);
		///    _paintProperties = RasterPaintProperties.Default;
		///    _paintProperties.PaintEngine = RasterPaintEngine.GdiPlus;
		///
		///    // Hook to the LoadImage event and load the file
		///    codecs.LoadImage += new EventHandler&lt;CodecsLoadImageEventArgs&gt;(codecs_LoadImage);
		///    codecs.Load(fileName);
		///    codecs.LoadImage -= new EventHandler&lt;CodecsLoadImageEventArgs&gt;(codecs_LoadImage);
		///
		///    _graphics.Dispose();
		///    _animator.Dispose();
		///    _animator = null;
		///
		///    _targetImage.Dispose();
		///
		///    codecs.Dispose();
		/// }
		///
		/// void codecs_LoadImage(object sender, CodecsLoadImageEventArgs e)
		/// {
		///    if((e.Flags &amp; CodecsLoadImageFlags.FirstRow) == CodecsLoadImageFlags.FirstRow)
		///       _animator.Append(e.Image);
		///
		///    _animator.ValidateLines(e.Row, e.Lines);
		///
		///    RasterImageAnimatorState state = _animator.State;
		///
		///    while(state != RasterImageAnimatorState.End)
		///    {
		///       state = _animator.Process();
		///
		///       LeadRect updateRect;
		///
		///       switch(state)
		///       {
		///          case RasterImageAnimatorState.WaitInput:
		///             _animator.CancelWait();
		///             break;
		///
		///          case RasterImageAnimatorState.PostClear:
		///          case RasterImageAnimatorState.PostRender:
		///             updateRect = _animator.GetUpdateRectangle(true);
		///             RasterImagePainter.Paint(_targetImage, _graphics, LeadRect.Empty, updateRect, _destRect, LeadRect.Empty, _paintProperties);
		///             break;
		///       }
		///
		///       break;
		///    }
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x06000D86 RID: 3462 RVA: 0x0001FDE0 File Offset: 0x0001F1E0
		public unsafe void Append(RasterImage image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			int num = 1;
			if (image.PageCount > 1)
			{
				num = image.Page;
				image.DisableEvents();
			}
			try
			{
				int num2;
				for (int i = 0; i < image.PageCount; i = num2)
				{
					num2 = i + 1;
					image.Page = num2;
					_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
					RasterException.CheckErrorCode(<Module>.L_AppendPlayback(this.a, ptr));
				}
			}
			finally
			{
				if (image.PageCount > 1)
				{
					if (image.Page != num)
					{
						image.Page = num;
					}
					image.EnableEvents();
				}
			}
		}

		/// <summary>Gets or sets the index of the current frame during animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that indicates the index of the current frame during animation playback.</value>
		/// <remarks>
		///   <para>You can use the <see cref="P:Leadtools.RasterImageAnimator.Index" /> property to skip frames during a playback if required.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example uses <see cref="P:Leadtools.RasterImageAnimator.Index" /> to skip frames during a playback</para>
		///   </para>
		///   <code lang="VB">      Sub RasterImageAnimatorIndexExample(ByVal panel As Panel)
		///    ' Initialize the RasterCodecs object
		///    Dim codecs As New RasterCodecs()
		///    ' Load the animated GIF file
		///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif")
		///    Dim animatedImage As RasterImage = codecs.Load(fileName)
		///
		///    ' Create the target image, we want it to be in the animated image size
		///    Dim targetImage As New RasterImage( _
		///       RasterMemoryFlags.Conventional, _
		///       animatedImage.AnimationGlobalSize.Width, _
		///       animatedImage.AnimationGlobalSize.Height, _
		///       animatedImage.BitsPerPixel, _
		///       animatedImage.Order, _
		///       animatedImage.ViewPerspective, _
		///       Nothing, _
		///       IntPtr.Zero, _
		///       0)
		///
		///    ' Copy the palette from the animated image to this newly created image
		///    animatedImage.CopyPaletteTo(targetImage)
		///
		///    ' Create the RasterImageAnimator object
		///    Dim animator As New RasterImageAnimator(targetImage, animatedImage)
		///
		///    ' Animate it
		///
		///    ' Use GDI+ paint engine to support transparent colors
		///    Dim props As RasterPaintProperties = RasterPaintProperties.Default
		///    props.PaintEngine = RasterPaintEngine.GdiPlus
		///
		///    Dim g As Graphics = panel.CreateGraphics()
		///
		///    Dim state As RasterImageAnimatorState
		///    Do
		///       Dim srcRect As New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
		///       Dim updateRect As LeadRect
		///       Dim destRect As LeadRect
		///       Dim index As Integer
		///
		///       state = animator.Process()
		///
		///       Select Case (state)
		///          Case RasterImageAnimatorState.WaitDelay, _
		///             RasterImageAnimatorState.WaitInputDelay, _
		///             RasterImageAnimatorState.Render
		///             'Continue processing
		///
		///          Case RasterImageAnimatorState.WaitInput
		///             ' In case the animated image has the "wait for user input" flags,
		///             ' cancel the waiting
		///             animator.CancelWait()
		///
		///          Case RasterImageAnimatorState.PreRender
		///             index = animator.Index
		///             index = index + 1
		///             animator.Index = index
		///
		///          Case RasterImageAnimatorState.PostRender
		///             ' Get the area in the target image that has changed
		///             updateRect = animator.GetUpdateRectangle(True)
		///
		///             ' Paint it
		///             destRect = New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
		///
		///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props)
		///       End Select
		///    Loop While (state &lt;&gt; RasterImageAnimatorState.End)
		///
		///    g.Dispose()
		///
		///    animator.Dispose()
		///
		///    targetImage.Dispose()
		///    animatedImage.Dispose()
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterImageAnimatorIndexExample(Panel panel)
		/// {
		///    // Initialize the RasterCodecs object
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    // Load the animated GIF file
		///    string fileName = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif");
		///    RasterImage animatedImage = codecs.Load(fileName);
		///
		///    // Create the target image, we want it to be in the animated image size
		///    RasterImage targetImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       animatedImage.AnimationGlobalSize.Width,
		///       animatedImage.AnimationGlobalSize.Height,
		///       animatedImage.BitsPerPixel,
		///       animatedImage.Order,
		///       animatedImage.ViewPerspective,
		///       null,
		///       IntPtr.Zero,
		///       0);
		///
		///    // Copy the palette from the animated image to this newly created image
		///    animatedImage.CopyPaletteTo(targetImage);
		///
		///    // Create the RasterImageAnimator object
		///    RasterImageAnimator animator = new RasterImageAnimator(targetImage, animatedImage);
		///
		///    // Animate it
		///
		///    // Use GDI+ paint engine to support transparent colors
		///    RasterPaintProperties props = RasterPaintProperties.Default;
		///    props.PaintEngine = RasterPaintEngine.GdiPlus;
		///
		///    Graphics g = panel.CreateGraphics();
		///
		///    RasterImageAnimatorState state;
		///    do
		///    {
		///       LeadRect srcRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
		///       LeadRect updateRect;
		///       LeadRect destRect;
		///       int index;
		///
		///       state = animator.Process();
		///
		///       switch(state)
		///       {
		///          case RasterImageAnimatorState.WaitDelay:
		///          case RasterImageAnimatorState.WaitInputDelay:
		///          case RasterImageAnimatorState.Render:
		///             // Continue processing
		///             break;
		///
		///          case RasterImageAnimatorState.WaitInput:
		///             // In case the animated image has the "wait for user input" flags,
		///             // cancel the waiting
		///             animator.CancelWait();
		///             break;
		///
		///          case RasterImageAnimatorState.PreRender:
		///             index = animator.Index;
		///             index++;
		///             animator.Index = index;
		///             break;
		///
		///          case RasterImageAnimatorState.PostRender:
		///             // Get the area in the target image that has changed
		///             updateRect = animator.GetUpdateRectangle(true);
		///
		///             // Paint it
		///             destRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
		///
		///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props);
		///             break;
		///
		///          default:
		///             break;
		///       }
		///    }
		///    while(state != RasterImageAnimatorState.End);
		///
		///    g.Dispose();
		///
		///    animator.Dispose();
		///
		///    targetImage.Dispose();
		///    animatedImage.Dispose();
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0001FE90 File Offset: 0x0001F290
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0001FEB0 File Offset: 0x0001F2B0
		public unsafe int Index
		{
			get
			{
				int result;
				RasterException.CheckErrorCode(<Module>.L_GetPlaybackIndex(this.a, &result));
				return result;
			}
			set
			{
				RasterException.CheckErrorCode(<Module>.L_SetPlaybackIndex(this.a, value));
			}
		}

		/// <summary>Gets the time remaining in the current wait state of an animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that indicates the time remaining in the current wait state of an animation playback.</value>
		/// <remarks>
		///   <para>The delay is in milliseconds (ms).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" />.</example>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x0001FED0 File Offset: 0x0001F2D0
		public unsafe int Delay
		{
			get
			{
				uint result;
				RasterException.CheckErrorCode(<Module>.L_GetPlaybackDelay(this.a, &result));
				return (int)result;
			}
		}

		/// <summary>Gets the current state of the animation playback engine. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImageAnimatorState" /> enumeration member that indicates current state of the animation playback engine.</value>
		/// <remarks>
		///   <para>Refer to <see cref="T:Leadtools.RasterImageAnimatorState" /> for description of the different states.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" />.</example>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0001FEF0 File Offset: 0x0001F2F0
		public unsafe RasterImageAnimatorState State
		{
			get
			{
				uint result = 0U;
				RasterException.CheckErrorCode(<Module>.L_GetPlaybackState(this.a, &result));
				return (RasterImageAnimatorState)result;
			}
		}

		/// <summary>Cancels the wait for user input and any delay during an animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <remarks>
		///   <para>The "Wait for user input" is supported by GIF89a and later standard. This flag gets set to the corresponding value if this image was loaded from
		///       a GIF file. Also, the value set in this property will be used if this image is saved as a GIF file. Otherwise, the LEADTOOLS toolkit will not use
		///       the value of this property.</para>
		///   <para>This flag is set in the <see cref="P:Leadtools.RasterImage.AnimationWaitUserInput">RasterImage.AnimationWaitUserInput</see> property. The animation playback
		///       engine will get into a wait state if it encounters this flag in a frame and the state of the playback will be
		///       <see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.WaitInput</see>. Use the <see cref="M:Leadtools.RasterImageAnimator.CancelWait" /> method to exit the wait state and move
		///       to the next frame</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" />.</example>
		// Token: 0x06000D8B RID: 3467 RVA: 0x0001FF14 File Offset: 0x0001F314
		public void CancelWait()
		{
			RasterException.CheckErrorCode(<Module>.L_CancelPlaybackWait(this.a));
		}

		/// <summary>Clears the update rectangle used for an animation playback, leaving an empty rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///   <para>
		///     <para>This example uses <see cref="M:Leadtools.RasterImageAnimator.ClearUpdateRectangle" /> to avoid painting odd numbered frames</para>
		///   </para>
		///   <code lang="VB">      Sub RasterImageAnimatorClearUpdateRectangleExample(ByVal panel As Panel)
		///    ' Initialize the RasterCodecs object
		///    Dim codecs As New RasterCodecs()
		///    ' Load the animated GIF file
		///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif")
		///    Dim animatedImage As RasterImage = codecs.Load(fileName)
		///
		///    ' Create the target image, we want it to be in the animated image size
		///    Dim targetImage As New RasterImage( _
		///       RasterMemoryFlags.Conventional, _
		///       animatedImage.AnimationGlobalSize.Width, _
		///       animatedImage.AnimationGlobalSize.Height, _
		///       animatedImage.BitsPerPixel, _
		///       animatedImage.Order, _
		///       animatedImage.ViewPerspective, _
		///       Nothing, _
		///       IntPtr.Zero, _
		///       0)
		///
		///    ' Copy the palette from the animated image to this newly created image
		///    animatedImage.CopyPaletteTo(targetImage)
		///
		///    ' Create the RasterImageAnimator object
		///    Dim animator As New RasterImageAnimator(targetImage, animatedImage)
		///
		///    ' Animate it
		///
		///    ' Use GDI+ paint engine to support transparent colors
		///    Dim props As RasterPaintProperties = RasterPaintProperties.Default
		///    props.PaintEngine = RasterPaintEngine.GdiPlus
		///
		///    Dim g As Graphics = panel.CreateGraphics()
		///
		///    Dim state As RasterImageAnimatorState
		///
		///    Do
		///       Dim srcRect As New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
		///       Dim updateRect As LeadRect
		///       Dim destRect As LeadRect
		///       Dim index As Integer
		///
		///       state = animator.Process()
		///
		///       Select Case (state)
		///          Case RasterImageAnimatorState.WaitDelay, _
		///             RasterImageAnimatorState.WaitInputDelay, _
		///             RasterImageAnimatorState.Render
		///             ' Continue processing
		///
		///          Case RasterImageAnimatorState.WaitInput
		///             ' In case the animated image has the "wait for user input" flags,
		///             ' cancel the waiting
		///             animator.CancelWait()
		///
		///          Case RasterImageAnimatorState.PostRender
		///             index = animator.Index
		///             If ((index Mod 2) &lt;&gt; 0) Then
		///                animator.ClearUpdateRectangle()
		///             End If
		///
		///             ' Get the area in the target image that has changed
		///             updateRect = animator.GetUpdateRectangle(True)
		///
		///             ' Paint it
		///             destRect = New LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight)
		///
		///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props)
		///       End Select
		///    Loop While (state &lt;&gt; RasterImageAnimatorState.End)
		///
		///    g.Dispose()
		///
		///    animator.Dispose()
		///
		///    targetImage.Dispose()
		///    animatedImage.Dispose()
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterImageAnimatorClearUpdateRectangleExample(Panel panel)
		/// {
		///    // Initialize the RasterCodecs object
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    // Load the animated GIF file
		///    string fileName = Path.Combine(LEAD_VARS.ImagesDir, "Eye.gif");
		///    RasterImage animatedImage = codecs.Load(fileName);
		///
		///    // Create the target image, we want it to be in the animated image size
		///    RasterImage targetImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       animatedImage.AnimationGlobalSize.Width,
		///       animatedImage.AnimationGlobalSize.Height,
		///       animatedImage.BitsPerPixel,
		///       animatedImage.Order,
		///       animatedImage.ViewPerspective,
		///       null,
		///       IntPtr.Zero,
		///       0);
		///
		///    // Copy the palette from the animated image to this newly created image
		///    animatedImage.CopyPaletteTo(targetImage);
		///
		///    // Create the RasterImageAnimator object
		///    RasterImageAnimator animator = new RasterImageAnimator(targetImage, animatedImage);
		///
		///    // Animate it
		///
		///    // Use GDI+ paint engine to support transparent colors
		///    RasterPaintProperties props = RasterPaintProperties.Default;
		///    props.PaintEngine = RasterPaintEngine.GdiPlus;
		///
		///    Graphics g = panel.CreateGraphics();
		///
		///    RasterImageAnimatorState state;
		///    do
		///    {
		///       LeadRect srcRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
		///       LeadRect updateRect;
		///       LeadRect destRect;
		///       int index;
		///
		///       state = animator.Process();
		///
		///       switch(state)
		///       {
		///          case RasterImageAnimatorState.WaitDelay:
		///          case RasterImageAnimatorState.WaitInputDelay:
		///          case RasterImageAnimatorState.Render:
		///             // Continue processing
		///             break;
		///
		///          case RasterImageAnimatorState.WaitInput:
		///             // In case the animated image has the "wait for user input" flags,
		///             // cancel the waiting
		///             animator.CancelWait();
		///             break;
		///
		///          case RasterImageAnimatorState.PostRender:
		///             index = animator.Index;
		///             if((index % 2) != 0)
		///                animator.ClearUpdateRectangle();
		///
		///             // Get the area in the target image that has changed
		///             updateRect = animator.GetUpdateRectangle(true);
		///
		///             // Paint it
		///             destRect = new LeadRect(0, 0, targetImage.ImageWidth, targetImage.ImageHeight);
		///
		///             RasterImagePainter.Paint(targetImage, g, srcRect, updateRect, destRect, destRect, props);
		///             break;
		///
		///          default:
		///             break;
		///       }
		///    }
		///    while(state != RasterImageAnimatorState.End);
		///
		///    g.Dispose();
		///
		///    animator.Dispose();
		///
		///    targetImage.Dispose();
		///    animatedImage.Dispose();
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x06000D8C RID: 3468 RVA: 0x0001FF34 File Offset: 0x0001F334
		public void ClearUpdateRectangle()
		{
			RasterException.CheckErrorCode(<Module>.L_ClearPlaybackUpdateRect(this.a));
		}

		/// <summary>Gets the update rectangle in the target image during an animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="clear">
		///   <strong>true</strong> if you want to clear the rectangle; <strong>false</strong> if you do not.</param>
		/// <returns>A <see cref="T:Leadtools.LeadRect" /> that this method will fill with the coordinates of the update rectangle.</returns>
		/// <remarks>
		///   <para>The rectangle uses image coordinates, and it is cumulative.</para>
		///   <para>You usually call this after the following states, which you can get with the <see cref="P:Leadtools.RasterImageAnimator.State" /> property:
		///       <list type="table"><listheader><term>Value</term><description>Meaning</description></listheader><item><term><see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.PostClear</see></term><description>Indicates that the target image has been cleared</description></item><item><term><see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.PostRender</see></term><description>that a frame has been rendered to the target image</description></item><item><term><see cref="T:Leadtools.RasterImageAnimatorState">RasterImageAnimatorState.PostDispose</see></term><description>Indicates that the current frame has been disposed of. The index is incremented after processing this state</description></item></list></para>
		///   <para>This method uses image coordinates to specify the update rectangle. Therefore, you must account for the image's view perspective. For more information,
		///       refer to <see cref="T:Leadtools.Topics.AccountingForViewPerspective">Accounting for View Perspective</see>.</para>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0001FF54 File Offset: 0x0001F354
		public unsafe LeadRect GetUpdateRectangle([MarshalAs(UnmanagedType.U1)] bool clear)
		{
			tagRECT tagRECT = 0;
			*(ref tagRECT + 4) = 0;
			*(ref tagRECT + 8) = 0;
			*(ref tagRECT + 12) = 0;
			int num = clear ? 1 : 0;
			RasterException.CheckErrorCode(<Module>.L_GetPlaybackUpdateRect(this.a, &tagRECT, num));
			IntPtr src = new IntPtr((void*)(&tagRECT));
			return GeneralConverter.ConvertRect(src);
		}

		/// <summary>Processes the next state during an animation playback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>A <see cref="T:Leadtools.RasterImageAnimatorState" /> enumeration member that describes the new state of the animation playback engine</returns>
		/// <remarks>
		///   <para>You should call this method in a loop to continually process the playback.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D8E RID: 3470 RVA: 0x0001FFA4 File Offset: 0x0001F3A4
		public unsafe RasterImageAnimatorState Process()
		{
			uint result = 0U;
			RasterException.CheckErrorCode(<Module>.L_ProcessPlayback(this.a, &result));
			this.a.UpdateCurrentBitmapHandle();
			return (RasterImageAnimatorState)result;
		}

		/// <summary>Validates lines of an image that was added during a <a href="ms-help://Leadtools.Help/Leadtools.DotNet175/Leadtools.Codecs/Leadtools.Codecs~Leadtools.Codecs.RasterCodecs~LoadImage_EV.html">RasterCodecs.LoadImage</a> event using the <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> function. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="row">Row number of the first line in the image to validate. In the <a href="ms-help://Leadtools.Help/Leadtools.DotNet175/Leadtools.Codecs/Leadtools.Codecs~Leadtools.Codecs.RasterCodecs~LoadImage_EV.html">RasterCodecs.LoadImage</a> event,
		///       this corresponds to the first line in the buffer.</param>
		/// <param name="lines">Number of lines to validate. In the <a href="ms-help://Leadtools.Help/Leadtools.DotNet175/Leadtools.Codecs/Leadtools.Codecs~Leadtools.Codecs.RasterCodecs~LoadImage_EV.html">RasterCodecs.LoadImage</a> event, this corresponds to the
		///       number of lines in the buffer.</param>
		/// <remarks>
		///   <para>The <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> method enables you to update an image in the <a href="ms-help://Leadtools.Help/Leadtools.DotNet175/Leadtools.Codecs/Leadtools.Codecs~Leadtools.Codecs.RasterCodecs~LoadImage_EV.html">RasterCodecs.LoadImage</a> event, so that you
		///       can play an animation file as it is being loaded. The <see cref="M:Leadtools.RasterImageAnimator.ValidateLines(System.Int32,System.Int32)" /> method lets you validate the lines that the animation playback engine will
		///       render to the target image.</para>
		///   <para>If you pass null (Nothing in VisualBasic) in the <paramref name="animatedImage" /> parameter for the <see cref="T:Leadtools.RasterImageAnimator" /> constructor, you can use
		///       the <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" /> method to add frames to the multi-frame image during the animation. This is useful if you want to play an animated file as it is being
		///       loaded. If you need to reference the multi-frame image after the animation, you can call the <see cref="M:Leadtools.RasterImageAnimator.Destroy" /> method before you dispose this
		///       <see cref="T:Leadtools.RasterImageAnimator" /> object.</para>
		///   <para>After you call <see cref="M:Leadtools.RasterImageAnimator.Destroy" />, this <see cref="T:Leadtools.RasterImageAnimator" /> object is invalid and you should only call the <see cref="M:Leadtools.RasterImageAnimator.Dispose" /> method
		///       afterwards.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImageAnimator.Append(Leadtools.RasterImage)" />.</example>
		// Token: 0x06000D8F RID: 3471 RVA: 0x0001FFD4 File Offset: 0x0001F3D4
		public void ValidateLines(int row, int lines)
		{
			RasterException.CheckErrorCode(<Module>.L_ValidatePlaybackLines(this.a, row, lines));
		}

		/// <summary>Releases all the resources used by this <see cref="T:Leadtools.RasterImageAnimator" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="disposing">
		///   <strong>true</strong> to release both managed and unmanaged resources; <strong>false</strong> to release only unmanaged resources.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D90 RID: 3472 RVA: 0x0001FC48 File Offset: 0x0001F048
		protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				this.a = null;
				HPLAYBACK__* ptr = this.a;
				if (ptr != null)
				{
					<Module>.L_DestroyPlayback(ptr, null);
					this.a = null;
				}
			}
			else
			{
				try
				{
					this.a();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		/// <summary>Releases all resources used by this <see cref="T:Leadtools.RasterImageAnimator" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <remarks>For more information, refer to <see cref="T:System.IDisposable" />.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D91 RID: 3473 RVA: 0x0001FC2C File Offset: 0x0001F02C
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This member overrides <see cref="M:System.Object.Finalize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <remarks>For more information, refer to <see cref="T:System.IDisposable" />.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
		// Token: 0x06000D92 RID: 3474 RVA: 0x0001FCA8 File Offset: 0x0001F0A8
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000B9D RID: 2973
		private unsafe HPLAYBACK__* a;

		// Token: 0x04000B9E RID: 2974
		private RasterImage a;
	}
}
