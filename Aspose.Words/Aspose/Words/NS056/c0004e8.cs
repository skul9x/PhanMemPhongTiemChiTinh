using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS011;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000471 RID: 1137
	internal class c0004e8
	{
		// Token: 0x060028CA RID: 10442 RVA: 0x000E0D9C File Offset: 0x000DEF9C
		internal c0004e8(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000E0DAC File Offset: 0x000DEFAC
		internal void m000cda(ShapeBase p0)
		{
			this.f00177e = true;
			this.m000006(p0);
			this.f00177e = false;
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000E0DC4 File Offset: 0x000DEFC4
		internal void m000006(ShapeBase p0)
		{
			this.m000006(p0, false);
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x000E0DD0 File Offset: 0x000DEFD0
		internal void m000006(ShapeBase p0, bool p1)
		{
			this.f001780 = true;
			this.m000ce1(p0, p1);
			this.f00177f = p0.p00027a;
			c0001be p00027b = p0.p00027b;
			int i = 0;
			while (i < p00027b.p000006)
			{
				int num = p00027b.m00006c(i);
				object obj = p00027b.m00006b(i);
				int num2 = num;
				if (num2 <= 652)
				{
					if (num2 <= 270)
					{
						if (num2 <= 137)
						{
							if (num2 != 4)
							{
								switch (num2)
								{
								case 119:
									this.m000cdc("fLockRotation", (bool)obj);
									break;
								case 120:
									this.m000cdc("fLockAspectRatio", (bool)obj);
									break;
								case 121:
									this.m000cdc("fLockPosition", (bool)obj);
									break;
								case 122:
									this.m000cdc("fLockAgainstSelect", (bool)obj);
									break;
								case 123:
									this.m000cdc("fLockCropping", (bool)obj);
									break;
								case 124:
									this.m000cdc("fLockVerticies", (bool)obj);
									break;
								case 125:
									this.m000cdc("fLockText", (bool)obj);
									break;
								case 126:
									this.m000cdc("fLockAdjustHandles", (bool)obj);
									break;
								case 127:
									this.m000cdc("fLockAgainstGrouping", (bool)obj);
									break;
								case 128:
									this.m000ce7("lTxid", (int)obj);
									break;
								case 129:
									this.m000ce7("dxTextLeft", (int)obj);
									break;
								case 130:
									this.m000ce7("dyTextTop", (int)obj);
									break;
								case 131:
									this.m000ce7("dxTextRight", (int)obj);
									break;
								case 132:
									this.m000ce7("dyTextBottom", (int)obj);
									break;
								case 133:
									this.m000ce7("WrapText", Convert.ToInt32(obj));
									break;
								case 134:
									this.m000ce7("scaleText", (int)obj);
									break;
								case 135:
									this.m000ce7("anchorText", Convert.ToInt32(obj));
									break;
								case 136:
									this.m000ce7("txflTextFlow", Convert.ToInt32(obj));
									break;
								case 137:
									this.m000ce7("cdirFont", Convert.ToInt32(obj));
									break;
								default:
									goto IL_2336;
								}
							}
							else
							{
								this.m000ce7("rotation", (int)obj);
							}
						}
						else
						{
							switch (num2)
							{
							case 187:
								this.m000ce7("fSelectText", (bool)obj);
								break;
							case 188:
								this.m000ce7("fAutoTextMargin", (bool)obj);
								break;
							case 189:
								this.m000ce7("fRotateText", (bool)obj);
								break;
							case 190:
								this.m000ce7("fFitShapeToText", (bool)obj);
								break;
							case 191:
								this.m000ce7("fFitTextToShape", (bool)obj);
								break;
							case 192:
								this.m000ce7("gtextUNICODE", (string)obj);
								break;
							case 193:
								this.m000ce7("gtextRTF", (bool)obj);
								break;
							case 194:
								goto IL_2336;
							case 195:
								this.m000ce7("gtextSize", (int)obj);
								break;
							case 196:
								this.m000ce7("gtextSpacing", (int)obj);
								break;
							case 197:
								this.m000ce7("gtextFont", (string)obj);
								break;
							default:
								switch (num2)
								{
								case 240:
									this.m000ce7("gtextFReverseRows", (bool)obj);
									break;
								case 241:
									this.m000ce7("fGtext", (bool)obj);
									break;
								case 242:
									this.m000ce7("gtextFVertical", (bool)obj);
									break;
								case 243:
									this.m000ce7("gtextFKern", (bool)obj);
									break;
								case 244:
									this.m000ce7("gtextFTight", (bool)obj);
									break;
								case 245:
									this.m000ce7("gtextFStretch", (bool)obj);
									break;
								case 246:
									this.m000ce7("gtextFShrinkFit", (bool)obj);
									break;
								case 247:
									this.m000ce7("gtextFBestFit", (bool)obj);
									break;
								case 248:
									this.m000ce7("gtextFNormalize", (bool)obj);
									break;
								case 249:
									this.m000ce7("gtextFDxMeasure", (bool)obj);
									break;
								case 250:
									this.m000ce7("gtextFBold", (bool)obj);
									break;
								case 251:
									this.m000ce7("gtextFItalic", (bool)obj);
									break;
								case 252:
									this.m000ce7("gtextFUnderline", (bool)obj);
									break;
								case 253:
									this.m000ce7("gtextFShadow", (bool)obj);
									break;
								case 254:
									this.m000ce7("gtextFSmallcaps", (bool)obj);
									break;
								case 255:
									this.m000ce7("gtextFStrikethrough", (bool)obj);
									break;
								case 256:
									this.m000ce7("cropFromTop", (int)obj);
									break;
								case 257:
									this.m000ce7("cropFromBottom", (int)obj);
									break;
								case 258:
									this.m000ce7("cropFromLeft", (int)obj);
									break;
								case 259:
									this.m000ce7("cropFromRight", (int)obj);
									break;
								case 260:
								case 261:
								case 262:
									goto IL_2336;
								case 263:
									this.m000ce7("pictureTransparent", (Color)obj);
									break;
								case 264:
									this.m000ce7("pictureContrast", (int)obj);
									break;
								case 265:
									this.m000ce7("pictureBrightness", (int)obj);
									break;
								case 266:
									this.m000ce7("pictureGamma", (int)obj);
									break;
								case 267:
									this.m000ce7("pictureId", (int)obj);
									break;
								case 268:
									this.m000ce7("pictureDblCrMod", (int)obj);
									break;
								case 269:
									this.m000ce7("pictureFillCrMod", (int)obj);
									break;
								case 270:
									this.m000ce7("pictureLineCrMod", (int)obj);
									break;
								default:
									goto IL_2336;
								}
								break;
							}
						}
					}
					else if (num2 <= 537)
					{
						switch (num2)
						{
						case 317:
							this.m000ce7("pictureGray", (bool)obj);
							break;
						case 318:
							this.m000ce7("pictureBiLevel", (bool)obj);
							break;
						case 319:
							this.m000ce7("pictureActive", (bool)obj);
							break;
						case 320:
						case 321:
						case 322:
						case 323:
						case 324:
						case 345:
						case 346:
						case 347:
						case 348:
						case 349:
						case 350:
						case 351:
						case 352:
						case 353:
						case 354:
						case 355:
						case 356:
						case 357:
						case 358:
						case 359:
						case 360:
						case 361:
						case 362:
						case 363:
						case 364:
						case 365:
						case 366:
						case 367:
						case 368:
						case 369:
						case 370:
						case 371:
						case 372:
						case 373:
						case 374:
						case 375:
						case 376:
						case 377:
						case 390:
						case 392:
						case 393:
						case 394:
						case 401:
						case 402:
						case 403:
						case 404:
						case 406:
						case 413:
						case 418:
						case 419:
						case 420:
						case 423:
						case 424:
						case 425:
						case 426:
						case 427:
						case 428:
						case 429:
						case 430:
						case 431:
						case 432:
						case 433:
						case 434:
						case 435:
						case 436:
						case 437:
						case 438:
						case 439:
						case 440:
						case 451:
						case 453:
						case 455:
						case 463:
						case 472:
						case 473:
						case 474:
						case 475:
						case 477:
						case 478:
						case 479:
							goto IL_2336;
						case 325:
							this.m000ce7("shapePath", 4);
							this.m000ce3("pVerticies", (c0002a3[])obj);
							break;
						case 326:
							this.m000ce8((c0002a2[])obj);
							break;
						case 327:
							this.m000ce7("adjustValue", (int)obj);
							break;
						case 328:
							this.m000ce7("adjust2Value", (int)obj);
							break;
						case 329:
							this.m000ce7("adjust3Value", (int)obj);
							break;
						case 330:
							this.m000ce7("adjust4Value", (int)obj);
							break;
						case 331:
							this.m000ce7("adjust5Value", (int)obj);
							break;
						case 332:
							this.m000ce7("adjust6Value", (int)obj);
							break;
						case 333:
							this.m000ce7("adjust7Value", (int)obj);
							break;
						case 334:
							this.m000ce7("adjust8Value", (int)obj);
							break;
						case 335:
							this.m000ce7("adjust9Value", (int)obj);
							break;
						case 336:
							this.m000ce7("adjust10Value", (int)obj);
							break;
						case 337:
							this.m000ce3("pConnectionSites", (c0002a3[])obj);
							break;
						case 338:
						case 414:
						case 415:
						case 416:
						case 417:
						case 421:
						case 422:
						case 476:
						case 480:
							break;
						case 339:
							this.m000ce7("xLimo", (int)obj);
							break;
						case 340:
							this.m000ce7("yLimo", (int)obj);
							break;
						case 341:
							this.m000ce4((c000191[])obj);
							break;
						case 342:
							this.m0008e5((c000193[])obj);
							break;
						case 343:
							this.m000ce5((c000190)obj);
							break;
						case 344:
							this.m000ce7("cxk", Convert.ToInt32(obj));
							break;
						case 378:
							this.m000ce7("fShadowOK", (bool)obj);
							break;
						case 379:
							this.m000ce7("f3DOK", (bool)obj);
							break;
						case 380:
							this.m000ce7("fLineOK", (bool)obj);
							break;
						case 381:
							this.m000ce7("fGtextOK", (bool)obj);
							break;
						case 382:
							this.m000ce7("fFillShadeShapeOK", (bool)obj);
							break;
						case 383:
							this.m000ce7("fFillOK", (bool)obj);
							break;
						case 384:
							this.m000ce7("fillType", Convert.ToInt32(obj));
							break;
						case 385:
						{
							Color p2 = (Color)obj;
							this.m000ce7("fillColor", p2);
							if (p2.A == 0)
							{
								this.m000ce7("fFilled", false);
								this.f001780 = false;
							}
							break;
						}
						case 386:
							this.m000ce7("fillOpacity", (int)obj);
							break;
						case 387:
							this.m000ce7("fillBackColor", (Color)obj);
							break;
						case 388:
							this.m000ce7("fillBackOpacity", (int)obj);
							break;
						case 389:
							this.m000ce7("fillCrMod", (int)obj);
							break;
						case 391:
							this.m000ce7("fillBlipName", (string)obj);
							break;
						case 395:
							this.m000ce7("fillAngle", (int)obj);
							break;
						case 396:
							this.m000ce7("fillFocus", (int)obj);
							break;
						case 397:
							this.m000ce7("fillToLeft", (int)obj);
							break;
						case 398:
							this.m000ce7("fillToTop", (int)obj);
							break;
						case 399:
							this.m000ce7("fillToRight", (int)obj);
							break;
						case 400:
							this.m000ce7("fillToBottom", (int)obj);
							break;
						case 405:
							this.m000ce7("fillDztype", Convert.ToInt32(obj));
							break;
						case 407:
							this.m000ce2((c0002a4[])obj);
							break;
						case 408:
							this.m000ce7("fillOriginX", (int)obj);
							break;
						case 409:
							this.m000ce7("fillOriginY", (int)obj);
							break;
						case 410:
							this.m000ce7("fillShapeOriginX", (int)obj);
							break;
						case 411:
							this.m000ce7("fillShapeOriginY", (int)obj);
							break;
						case 412:
							this.m000ce7("fillShadeType", Convert.ToInt32(obj));
							break;
						case 441:
							this.m000ce7("fRecolorFillAsPicture", (bool)obj);
							break;
						case 442:
							this.m000ce7("fUseShapeAnchor", (bool)obj);
							break;
						case 443:
							if (this.f001780)
							{
								this.m000ce7("fFilled", (bool)obj);
							}
							break;
						case 444:
							this.m000ce7("fHitTestFill", (bool)obj);
							break;
						case 445:
							this.m000ce7("fillShape", (bool)obj);
							break;
						case 446:
							this.m000ce7("fillUseRect", (bool)obj);
							break;
						case 447:
							this.m000ce7("fNoFillHitTest", (bool)obj);
							break;
						case 448:
							this.m000ce7("lineColor", (Color)obj);
							break;
						case 449:
							this.m000ce7("lineOpacity", (int)obj);
							break;
						case 450:
							this.m000ce7("lineBackColor", (Color)obj);
							break;
						case 452:
							this.m000ce7("lineType", Convert.ToInt32(obj));
							break;
						case 454:
							this.m000ce7("lineFillBlipName", (string)obj);
							break;
						case 456:
							this.m000ce7("lineFillWidth", (int)obj);
							break;
						case 457:
							this.m000ce7("lineFillHeight", (int)obj);
							break;
						case 458:
							this.m000ce7("lineFillDztype", Convert.ToInt32(obj));
							break;
						case 459:
							this.m000ce7("lineWidth", (int)obj);
							break;
						case 460:
							this.m000ce7("lineMiterLimit", (int)obj);
							break;
						case 461:
							this.m000ce7("lineStyle", Convert.ToInt32(obj));
							break;
						case 462:
							this.m000ce7("lineDashing", Convert.ToInt32(obj));
							break;
						case 464:
							this.m000ce7("lineStartArrowhead", Convert.ToInt32(obj));
							break;
						case 465:
							this.m000ce7("lineEndArrowhead", Convert.ToInt32(obj));
							break;
						case 466:
							this.m000ce7("lineStartArrowWidth", Convert.ToInt32(obj));
							break;
						case 467:
							this.m000ce7("lineStartArrowLength", Convert.ToInt32(obj));
							break;
						case 468:
							this.m000ce7("lineEndArrowWidth", Convert.ToInt32(obj));
							break;
						case 469:
							this.m000ce7("lineEndArrowLength", Convert.ToInt32(obj));
							break;
						case 470:
							this.m000ce7("lineJoinStyle", Convert.ToInt32(obj));
							break;
						case 471:
							this.m000ce7("lineEndCapStyle", Convert.ToInt32(obj));
							break;
						default:
							switch (num2)
							{
							case 507:
								this.m000ce7("fArrowheadsOK", (bool)obj);
								break;
							case 508:
								this.m000ce7("fLine", (bool)obj);
								break;
							case 509:
								this.m000ce7("fHitTestLine", (bool)obj);
								break;
							case 510:
							case 530:
							case 531:
							case 532:
							case 534:
							case 535:
							case 536:
								goto IL_2336;
							case 511:
								this.m000ce7("fNoLineDrawDash", (bool)obj);
								break;
							case 512:
								this.m000ce7("shadowType", Convert.ToInt32(obj));
								break;
							case 513:
								this.m000ce7("shadowColor", (Color)obj);
								break;
							case 514:
								this.m000ce7("shadowHighlight", (Color)obj);
								break;
							case 515:
								this.m000ce7("shadowCrMod", (int)obj);
								break;
							case 516:
								this.m000ce7("shadowOpacity", (int)obj);
								break;
							case 517:
								this.m000ce7("shadowOffsetX", (int)obj);
								break;
							case 518:
								this.m000ce7("shadowOffsetY", (int)obj);
								break;
							case 519:
								this.m000ce7("shadowSecondOffsetX", (int)obj);
								break;
							case 520:
								this.m000ce7("shadowSecondOffsetY", (int)obj);
								break;
							case 521:
								this.m000ce7("shadowScaleXToX", (int)obj);
								break;
							case 522:
								this.m000ce7("shadowScaleYToX", (int)obj);
								break;
							case 523:
								this.m000ce7("shadowScaleXToY", (int)obj);
								break;
							case 524:
								this.m000ce7("shadowScaleYToY", (int)obj);
								break;
							case 525:
								this.m000ce7("shadowPerspectiveX", (int)obj);
								break;
							case 526:
								this.m000ce7("shadowPerspectiveY", (int)obj);
								break;
							case 527:
								this.m000ce7("shadowWeight", (int)obj);
								break;
							case 528:
								this.m000ce7("shadowOriginX", (int)obj);
								break;
							case 529:
								this.m000ce7("shadowOriginY", (int)obj);
								break;
							case 533:
							case 537:
								break;
							default:
								goto IL_2336;
							}
							break;
						}
					}
					else
					{
						switch (num2)
						{
						case 574:
							this.m000ce7("fShadow", (bool)obj);
							break;
						case 575:
							this.m000ce7("fShadowObscured", (bool)obj);
							break;
						case 576:
							this.m000ce7("perspectiveType", Convert.ToInt32(obj));
							break;
						case 577:
							this.m000ce7("perspectiveOffsetX", (int)obj);
							break;
						case 578:
							this.m000ce7("perspectiveOffsetY", (int)obj);
							break;
						case 579:
							this.m000ce7("perspectiveScaleXToX", (int)obj);
							break;
						case 580:
							this.m000ce7("perspectiveScaleYToX", (int)obj);
							break;
						case 581:
							this.m000ce7("perspectiveScaleXToY", (int)obj);
							break;
						case 582:
							this.m000ce7("perspectiveScaleYToY", (int)obj);
							break;
						case 583:
							this.m000ce7("perspectivePerspectiveX", (int)obj);
							break;
						case 584:
							this.m000ce7("perspectivePerspectiveY", (int)obj);
							break;
						case 585:
							this.m000ce7("perspectiveWeight", (int)obj);
							break;
						case 586:
							this.m000ce7("perspectiveOriginX", (int)obj);
							break;
						case 587:
							this.m000ce7("perspectiveOriginY", (int)obj);
							break;
						default:
							switch (num2)
							{
							case 639:
								this.m000ce7("fPerspective", (bool)obj);
								break;
							case 640:
								this.m000ce7("c3DSpecularAmt", (int)obj);
								break;
							case 641:
								this.m000ce7("c3DDiffuseAmt", (int)obj);
								break;
							case 642:
								this.m000ce7("c3DShininess", (int)obj);
								break;
							case 643:
								this.m000ce7("c3DEdgeThickness", (int)obj);
								break;
							case 644:
								this.m000ce7("c3DExtrudeForward", (int)obj);
								break;
							case 645:
								this.m000ce7("c3DExtrudeBackward", (int)obj);
								break;
							case 646:
								this.m000ce7("c3DExtrudePlane", Convert.ToInt32(obj));
								break;
							case 647:
								this.m000ce7("c3DExtrusionColor", (Color)obj);
								break;
							case 648:
								this.m000ce7("c3DCrMod", (int)obj);
								break;
							case 649:
							case 650:
							case 651:
								goto IL_2336;
							case 652:
								break;
							default:
								goto IL_2336;
							}
							break;
						}
					}
				}
				else if (num2 <= 1087)
				{
					if (num2 <= 837)
					{
						switch (num2)
						{
						case 700:
							this.m000ce7("f3D", (bool)obj);
							break;
						case 701:
							this.m000ce7("fc3DMetallic", (bool)obj);
							break;
						case 702:
							this.m000ce7("fc3DUseExtrusionColor", (bool)obj);
							break;
						case 703:
							this.m000ce7("fc3DLightFace", (bool)obj);
							break;
						case 704:
							this.m000ce7("c3DYRotationAngle", (int)obj);
							break;
						case 705:
							this.m000ce7("c3DXRotationAngle", (int)obj);
							break;
						case 706:
							this.m000ce7("c3DRotationAxisX", (int)obj);
							break;
						case 707:
							this.m000ce7("c3DRotationAxisY", (int)obj);
							break;
						case 708:
							this.m000ce7("c3DRotationAxisZ", (int)obj);
							break;
						case 709:
							this.m000ce7("c3DRotationAngle", (int)obj);
							break;
						case 710:
							this.m000ce7("c3DRotationCenterX", (int)obj);
							break;
						case 711:
							this.m000ce7("c3DRotationCenterY", (int)obj);
							break;
						case 712:
							this.m000ce7("c3DRotationCenterZ", (int)obj);
							break;
						case 713:
							this.m000ce7("c3DRenderMode", Convert.ToInt32(obj));
							break;
						case 714:
							this.m000ce7("c3DTolerance", (int)obj);
							break;
						case 715:
							this.m000ce7("c3DXViewpoint", (int)obj);
							break;
						case 716:
							this.m000ce7("c3DYViewpoint", (int)obj);
							break;
						case 717:
							this.m000ce7("c3DZViewpoint", (int)obj);
							break;
						case 718:
							this.m000ce7("c3DOriginX", (int)obj);
							break;
						case 719:
							this.m000ce7("c3DOriginY", (int)obj);
							break;
						case 720:
							this.m000ce7("c3DSkewAngle", (int)obj);
							break;
						case 721:
							this.m000ce7("c3DSkewAmount", (int)obj);
							break;
						case 722:
							this.m000ce7("c3DAmbientIntensity", (int)obj);
							break;
						case 723:
							this.m000ce7("c3DKeyX", (int)obj);
							break;
						case 724:
							this.m000ce7("c3DKeyY", (int)obj);
							break;
						case 725:
							this.m000ce7("c3DKeyZ", (int)obj);
							break;
						case 726:
							this.m000ce7("c3DKeyIntensity", (int)obj);
							break;
						case 727:
							this.m000ce7("c3DFillX", (int)obj);
							break;
						case 728:
							this.m000ce7("c3DFillY", (int)obj);
							break;
						case 729:
							this.m000ce7("c3DFillZ", (int)obj);
							break;
						case 730:
							this.m000ce7("c3DFillIntensity", (int)obj);
							break;
						case 731:
						case 732:
						case 733:
						case 734:
						case 735:
						case 736:
						case 737:
						case 738:
						case 739:
						case 740:
						case 741:
						case 742:
						case 743:
						case 744:
						case 745:
						case 746:
						case 747:
						case 748:
						case 749:
						case 750:
						case 751:
						case 752:
						case 753:
						case 754:
						case 755:
						case 756:
						case 757:
						case 758:
						case 759:
						case 760:
						case 761:
						case 762:
						case 768:
						case 769:
						case 770:
						case 775:
						case 776:
							goto IL_2336;
						case 763:
							this.m000ce7("fc3DConstrainRotation", (bool)obj);
							break;
						case 764:
							this.m000ce7("fC3DRotationCenterAuto", (bool)obj);
							break;
						case 765:
							this.m000ce7("fc3DParallel", (bool)obj);
							break;
						case 766:
							this.m000ce7("fc3DKeyHarsh", (bool)obj);
							break;
						case 767:
							this.m000ce7("fc3DFillHarsh", (bool)obj);
							break;
						case 771:
							this.m000ce7("cxstyle", Convert.ToInt32(obj));
							break;
						case 772:
							this.m000ce7("bWMode", Convert.ToInt32(obj));
							break;
						case 773:
							this.m000ce7("bWModePureBW", Convert.ToInt32(obj));
							break;
						case 774:
							this.m000ce7("bWModeBW", Convert.ToInt32(obj));
							break;
						case 777:
							this.m000ce7("dgmLayout", Convert.ToInt32(obj));
							break;
						case 778:
							this.m000ce7("dgmNodeKind", Convert.ToInt32(obj));
							break;
						case 779:
							break;
						default:
							switch (num2)
							{
							case 826:
								this.m000ce7("fOleIcon", (bool)obj);
								break;
							case 827:
								this.m000ce7("fPreferRelativeResize", (bool)obj);
								break;
							case 828:
								this.m000cdc("fLockShapeType", (bool)obj);
								break;
							case 829:
							case 831:
								goto IL_2336;
							case 830:
								this.m000ce7("fDeleteAttachedObject", (bool)obj);
								break;
							case 832:
								this.m000ce7("spcot", Convert.ToInt32(obj));
								break;
							case 833:
								this.m000ce7("dxyCalloutGap", (int)obj);
								break;
							case 834:
								this.m000ce7("spcoa", Convert.ToInt32(obj));
								break;
							case 835:
								this.m000ce7("spcod", Convert.ToInt32(obj));
								break;
							case 836:
								this.m000ce7("dxyCalloutDropSpecified", (int)obj);
								break;
							case 837:
								this.m000ce7("dxyCalloutLengthSpecified", (int)obj);
								break;
							default:
								goto IL_2336;
							}
							break;
						}
					}
					else
					{
						switch (num2)
						{
						case 889:
							this.m000ce7("fCallout", (bool)obj);
							break;
						case 890:
							this.m000ce7("fCalloutAccentBar", (bool)obj);
							break;
						case 891:
							this.m000ce7("fCalloutTextBorder", (bool)obj);
							break;
						case 892:
							this.m000ce7("fCalloutMinusX", (bool)obj);
							break;
						case 893:
							this.m000ce7("fCalloutMinusY", (bool)obj);
							break;
						case 894:
							this.m000ce7("fCalloutDropAuto", (bool)obj);
							break;
						case 895:
							this.m000ce7("fCalloutLengthSpecified", (bool)obj);
							break;
						case 896:
							this.m000ce7("wzName", (string)obj);
							break;
						case 897:
							this.m000ce7("wzDescription", (string)obj);
							break;
						case 898:
						case 938:
						case 944:
						case 949:
						case 951:
							break;
						case 899:
						case 905:
						case 906:
						case 907:
						case 908:
						case 917:
						case 918:
						case 921:
						case 927:
						case 928:
						case 929:
						case 930:
						case 931:
						case 932:
						case 933:
						case 934:
						case 935:
						case 936:
						case 937:
						case 939:
						case 940:
						case 941:
						case 942:
						case 943:
							goto IL_2336;
						case 900:
							if (p0.IsTopLevel)
							{
								this.m000ce7("dxWrapDistLeft", (int)obj);
							}
							break;
						case 901:
							if (p0.IsTopLevel)
							{
								this.m000ce7("dyWrapDistTop", (int)obj);
							}
							break;
						case 902:
							if (p0.IsTopLevel)
							{
								this.m000ce7("dxWrapDistRight", (int)obj);
							}
							break;
						case 903:
							if (p0.IsTopLevel)
							{
								this.m000ce7("dyWrapDistBottom", (int)obj);
							}
							break;
						case 904:
							this.m000ce7("lidRegroup", (int)obj);
							break;
						case 909:
							this.m000ce7("wzTooltip", (string)obj);
							break;
						case 910:
							this.m000ce7("wzScript", (string)obj);
							break;
						case 911:
							if (p0.IsTopLevel)
							{
								this.m000ce7("posh", Convert.ToInt32(obj));
							}
							break;
						case 912:
							if (p0.IsTopLevel)
							{
								this.m000ce7("posrelh", Convert.ToInt32(obj));
							}
							break;
						case 913:
							if (p0.IsTopLevel)
							{
								this.m000ce7("posv", Convert.ToInt32(obj));
							}
							break;
						case 914:
							if (p0.IsTopLevel)
							{
								this.m000ce7("posrelv", Convert.ToInt32(obj));
							}
							break;
						case 915:
							this.m000ce7("pctHR", (int)obj);
							break;
						case 916:
							this.m000ce7("alignHR", Convert.ToInt32(obj));
							break;
						case 919:
							this.m000ce7("wzScriptExtAttr", (string)obj);
							break;
						case 920:
							this.m000ce7("scriptLang", (int)obj);
							break;
						case 922:
							this.m000ce7("wzScriptLangAttr", (string)obj);
							break;
						case 923:
							this.m000ce7("borderTopColor", (Color)obj);
							break;
						case 924:
							this.m000ce7("borderLeftColor", (Color)obj);
							break;
						case 925:
							this.m000ce7("borderBottomColor", (Color)obj);
							break;
						case 926:
							this.m000ce7("borderRightColor", (Color)obj);
							break;
						case 945:
							this.m000ce7("fIsBullet", (bool)obj);
							break;
						case 946:
							this.m000ce7("fStandardHR", (bool)obj);
							break;
						case 947:
							this.m000ce7("fNoshadeHR", (bool)obj);
							break;
						case 948:
						{
							bool flag = (bool)obj;
							this.m000ce7("fHorizRule", flag);
							if (flag)
							{
								this.m000ce7("dxHeightHR", c00026e.m00040b(p0.Height));
								this.m000ce7("dxWidthHR", c00026e.m00040b(p0.Width));
							}
							break;
						}
						case 950:
							if (p0.IsTopLevel)
							{
								this.m000ce7("fAllowOverlap", (bool)obj);
							}
							break;
						case 952:
							this.m000ce7("fScriptAnchor", (bool)obj);
							break;
						case 953:
							this.m000ce7("fEditedWrap", (bool)obj);
							break;
						case 954:
							if (p0.IsTopLevel)
							{
								this.m000ce7("fBehindDocument", (bool)obj);
							}
							break;
						case 955:
							this.m000ce7("fOnDblClickNotify", (bool)obj);
							break;
						case 956:
							this.m000ce7("fIsButton", (bool)obj);
							break;
						case 957:
							this.m000ce7("fOneD", (bool)obj);
							break;
						case 958:
							this.m000ce7("fHidden", (bool)obj);
							break;
						case 959:
							this.m000ce7("fPrint", (bool)obj);
							break;
						default:
							if (num2 != 1087)
							{
								goto IL_2336;
							}
							break;
						}
					}
				}
				else if (num2 <= 1342)
				{
					switch (num2)
					{
					case 1280:
					{
						enum000294 @enum = (enum000294)obj;
						if (@enum >= enum000294.f000c90)
						{
							this.m000ce7("dgmt", Convert.ToInt32(obj));
						}
						break;
					}
					case 1281:
						this.m000ce7("dgmtStyle", (int)obj);
						break;
					case 1282:
					case 1283:
						break;
					case 1284:
						this.m000ce6((c0001c6[])obj);
						break;
					case 1285:
						this.m000ce7("dgmScaleX", (int)obj);
						break;
					case 1286:
						this.m000ce7("dgmScaleY", (int)obj);
						break;
					case 1287:
						this.m000ce7("dgmDefaultFontSize", (int)obj);
						break;
					case 1288:
						this.m000ce7("dgmConstrainBounds", (int[])obj);
						break;
					default:
						switch (num2)
						{
						case 1340:
							this.m000ce7("fDoFormat", (bool)obj);
							break;
						case 1341:
							this.m000ce7("fReverse", (bool)obj);
							break;
						case 1342:
							this.m000ce7("fDoLayout", (bool)obj);
							break;
						default:
							goto IL_2336;
						}
						break;
					}
				}
				else
				{
					switch (num2)
					{
					case 1984:
					case 1985:
					case 1986:
					case 1987:
						break;
					default:
						switch (num2)
						{
						case 4096:
							this.m000cde((FlipOrientation)obj);
							break;
						case 4097:
						case 4098:
						case 4099:
						case 4102:
						case 4103:
						case 4104:
						case 4106:
						case 4107:
						case 4108:
						case 4109:
						case 4112:
						case 4113:
						case 4121:
						case 4122:
							break;
						case 4100:
						case 4101:
						case 4105:
						case 4114:
						case 4115:
						case 4116:
						case 4117:
						case 4118:
						case 4119:
						case 4120:
						case 4123:
						case 4124:
							goto IL_2336;
						case 4110:
							this.m000cdd("lineFillBlip", (byte[])obj, (enum00029f)p00027b.m0006a1(4121));
							break;
						case 4111:
							this.m000cdd("fillBlip", (byte[])obj, (enum00029f)p00027b.m0006a1(4122));
							break;
						case 4125:
							if (!p0.IsGroup)
							{
								this.m000ce7("geoLeft", (int)obj);
							}
							break;
						case 4126:
							if (!p0.IsGroup)
							{
								this.m000ce7("geoTop", (int)obj);
							}
							break;
						case 4127:
							if (!p0.IsGroup)
							{
								this.m000ce7("geoRight", p0.p000629 + (int)obj);
							}
							break;
						case 4128:
							if (!p0.IsGroup)
							{
								this.m000ce7("geoBottom", p0.p00062a + (int)obj);
							}
							break;
						default:
							goto IL_2336;
						}
						break;
					}
				}
				IL_233C:
				i++;
				continue;
				IL_2336:
				bool flag2 = c0004e8.f00000d;
				goto IL_233C;
			}
			this.m000cdf(p0.ShapeType);
			this.m000ce0(p0);
			if (this.f00177e)
			{
				this.m000ce7("fBackground", true);
			}
			if (this.f00177f)
			{
				this.m000ce7("fPseudoInline", true);
			}
			this.m000cdd(p0);
			if (p0.p00062d)
			{
				this.m0005b0(p0);
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000E317C File Offset: 0x000E137C
		internal void m000cdb(ShapeBase p0)
		{
			this.p000277.m000cc3("\\defshp");
			this.p000277.m000cc3("\\shplid", p0.p0000a6);
			this.m000cdf(ShapeType.Image);
			this.m000ce7("fFlipH", false);
			this.m000ce7("fFlipV", false);
			this.m000ce7("fLockRotation", true);
			this.m000ce7("fLockPosition", true);
			this.m000ce7("fLayoutInCell", true);
			this.m000ce7("fPseudoInline", true);
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x000E3200 File Offset: 0x000E1400
		private void m000cdc(string p0, bool p1)
		{
			this.m000ce7(p0, !this.f00177f && p1);
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x000E3218 File Offset: 0x000E1418
		private void m000cdd(ShapeBase p0)
		{
			if (p0.CanHaveImage)
			{
				Shape shape = (Shape)p0;
				ImageData imageData = shape.ImageData;
				if (imageData.IsLink)
				{
					this.m000ce7("pibName", imageData.SourceFullName);
					this.m000ce7("pibFlags", imageData.IsLinkOnly ? 14 : 10);
				}
				else
				{
					this.m000ce7("pibName", imageData.Title);
				}
				if (!imageData.p0002e3)
				{
					return;
				}
				if (p0.IsInline)
				{
					return;
				}
				this.m000ce9("pib");
				c0004e4 c0004e = new c0004e4(this.f000129, shape);
				c0004e.m000006(false);
				this.m000cea();
			}
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x000E32BC File Offset: 0x000E14BC
		private void m000cdd(string p0, byte[] p1, enum00029f p2)
		{
			this.m000ce9(p0);
			c0004e4 c0004e = new c0004e4(this.f000129, p1);
			c0004e.m000006(true, p2);
			this.m000cea();
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000E32EC File Offset: 0x000E14EC
		private void m0005b0(ShapeBase p0)
		{
			string href = p0.HRef;
			this.m000ce9("pihlShape");
			this.p000277.m000cc7("\\*\\hl");
			this.p000277.m000cc9("\\hlsrc", c0001c4.m000669(href));
			this.p000277.m000cc9("\\hlloc", c0001c4.m00066a(href));
			this.p000277.m000cc9("\\hlfr", href);
			this.p000277.m000cc8();
			this.m000cea();
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x000E336C File Offset: 0x000E156C
		private void m000cde(FlipOrientation p0)
		{
			this.m000ce7("fFlipH", p0 == FlipOrientation.Horizontal || p0 == FlipOrientation.Both);
			this.m000ce7("fFlipV", p0 == FlipOrientation.Vertical || p0 == FlipOrientation.Both);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x000E339C File Offset: 0x000E159C
		private void m000cdf(ShapeType p0)
		{
			switch (p0)
			{
			case ShapeType.OleObject:
				break;
			case ShapeType.Group:
				return;
			default:
				if (p0 != ShapeType.OleControl)
				{
					this.m000ce7("shapeType", (int)p0);
					return;
				}
				break;
			}
			this.m000ce7("shapeType", 75);
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x000E33E4 File Offset: 0x000E15E4
		private void m000ce0(ShapeBase p0)
		{
			if (p0.IsTopLevel && !p0.IsGroup)
			{
				return;
			}
			if (p0.p000621)
			{
				return;
			}
			int p;
			int p2;
			int p3;
			int p4;
			if (p0.IsTopLevel)
			{
				p = p0.CoordOrigin.X;
				p2 = p0.CoordOrigin.X + p0.CoordSize.Width;
				p3 = p0.CoordOrigin.Y;
				p4 = p0.CoordOrigin.Y + p0.CoordSize.Height;
			}
			else
			{
				p = (int)p0.Left;
				p2 = (int)(p0.Left + p0.Width);
				p3 = (int)p0.Top;
				p4 = (int)(p0.Top + p0.Height);
			}
			if (p0.IsGroup)
			{
				this.m000ce7("groupLeft", p);
				this.m000ce7("groupRight", p2);
				this.m000ce7("groupTop", p3);
				this.m000ce7("groupBottom", p4);
			}
			if (!p0.IsTopLevel)
			{
				this.m000ce7("relLeft", p);
				this.m000ce7("relRight", p2);
				this.m000ce7("relTop", p3);
				this.m000ce7("relBottom", p4);
			}
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000E351C File Offset: 0x000E171C
		private void m000ce1(ShapeBase p0, bool p1)
		{
			this.p000277.m000cc3("\\shplid", p0.p0000a6);
			bool flag = p0.IsInline && !p0.p00061f;
			bool flag2 = this.f00177e || (p0.IsTopLevel && !flag);
			if (flag2)
			{
				this.p000277.m000cc3("\\shpleft", c00026e.m00040b(p0.Left));
				this.p000277.m000cc3("\\shpright", c00026e.m00040b(p0.Left + p0.Width));
				this.p000277.m000cc3("\\shptop", c00026e.m00040b(p0.Top));
				this.p000277.m000cc3("\\shpbottom", c00026e.m00040b(p0.Top + p0.Height));
				this.p000277.m000cc3("\\shpfhdr", p1 ? "1" : "0");
				this.p000277.m000cc3("\\shpz", p0.p000627);
				this.p000277.m000cc3("\\shpfblwtxt", p0.BehindText ? "1" : "0");
				this.p000277.m000cc3(c0003a9.m000ade(p0.RelativeHorizontalPosition));
				this.p000277.m000cc3("\\shpbxignore");
				this.p000277.m000cc3(c0003a9.m000ae0(p0.RelativeVerticalPosition));
				this.p000277.m000cc3("\\shpbyignore");
				this.p000277.m000cc3("\\shpwr", (p0.WrapType == WrapType.Inline) ? 3 : Convert.ToInt32(p0.WrapType));
				this.p000277.m000cc3("\\shpwrk", Convert.ToInt32(p0.WrapSide));
				this.p000277.m000cc4("\\shplockanchor", p0.AnchorLocked);
			}
			if (p0.IsTopLevel)
			{
				this.m000ce7("fLayoutInCell", p0.p000626);
			}
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000E3710 File Offset: 0x000E1910
		private void m000ce2(c0002a4[] p0)
		{
			this.m000ce9("fillShadeColors");
			this.m000ceb(p0.Length, 8);
			for (int i = 0; i < p0.Length; i++)
			{
				c0002a4 c0002a = p0[i];
				this.m000cee(c00004d.m00009c(c0002a.f0008dd), c0002a.f000cde, i == p0.Length - 1);
			}
			this.m000cea();
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x000E3774 File Offset: 0x000E1974
		private void m000ce3(string p0, c0002a3[] p1)
		{
			this.m000ce9(p0);
			this.m000ceb(p1.Length, 8);
			for (int i = 0; i < p1.Length; i++)
			{
				c0002a3 c0002a = p1[i];
				this.m000cee(c00026a.m0007e5(c0002a.f000cdc), c00026a.m0007e5(c0002a.f000cdd), i == p1.Length - 1);
			}
			this.m000cea();
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x000E37DC File Offset: 0x000E19DC
		private void m000ce4(c000191[] p0)
		{
			this.m000ce9("pAdjustHandles");
			this.m000cec(p0.Length, 36);
			foreach (c000191 c in p0)
			{
				this.p000277.m000cd0(c.m00053b());
				this.p000277.m000cd0(c.f0007dc.f00075f);
				this.p000277.m000cd0(c.f0007dd.f00075f);
				this.p000277.m000cd0(c.f0007de.f00075f);
				this.p000277.m000cd0(c.f0007df.f00075f);
				this.p000277.m000cd0(c.f0007e0.f00075f);
				this.p000277.m000cd0(c.f0007e1.f00075f);
				this.p000277.m000cd0(c.f0007e2.f00075f);
				this.p000277.m000cd0(c.f0007e3.f00075f);
			}
			this.m000cea();
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000E38F0 File Offset: 0x000E1AF0
		private void m0008e5(c000193[] p0)
		{
			this.m000ce9("pGuides");
			this.m000ceb(p0.Length, 8);
			for (int i = 0; i < p0.Length; i++)
			{
				c000193 c = p0[i];
				int num = 0;
				num |= (int)((byte)c.f000897);
				num |= c.f000088 << 8;
				num |= c.f000898 << 16;
				int num2 = 0;
				num2 |= c.f000899;
				num2 |= c.f00089a << 16;
				this.m000cee(num, num2, i == p0.Length - 1);
			}
			this.m000cea();
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000E3984 File Offset: 0x000E1B84
		private void m000ce5(c000190 p0)
		{
			this.m000ce9("pInscribe");
			this.m000cec(1, 16);
			this.p000277.m000cd0(c00026a.m0007e5(p0.f0007d2));
			this.p000277.m000cd0(c00026a.m0007e5(p0.f000098));
			this.p000277.m000cd0(c00026a.m0007e5(p0.f0007d3));
			this.p000277.m000cd0(c00026a.m0007e5(p0.f0007d4));
			this.m000cea();
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000E3A08 File Offset: 0x000E1C08
		private void m000ce6(c0001c6[] p0)
		{
			this.m000ce9("pRelationTbl");
			this.m000cec(p0.Length, 12);
			foreach (c0001c6 c0001c in p0)
			{
				this.p000277.m000cd0(c0001c.f000944);
				this.p000277.m000cd0(c0001c.f000945);
				this.p000277.m000cd0(c0001c.f000946);
			}
			this.m000cea();
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000E3A84 File Offset: 0x000E1C84
		private void m000ce7(string p0, bool p1)
		{
			this.m000ce7(p0, p1 ? "1" : "0");
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000E3A9C File Offset: 0x000E1C9C
		private void m000ce7(string p0, int p1)
		{
			this.m000ce7(p0, p1.ToString());
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000E3AAC File Offset: 0x000E1CAC
		private void m000ce8(c0002a2[] p0)
		{
			this.m000ce9("pSegmentInfo");
			this.m000ceb(p0.Length, 2);
			for (int i = 0; i < p0.Length; i++)
			{
				int p = c00026b.m0007ee(p0[i]);
				bool p2 = i == p0.Length - 1;
				this.m000ced(p, p2);
			}
			this.m000cea();
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000E3B08 File Offset: 0x000E1D08
		private void m000ce7(string p0, int[] p1)
		{
			this.m000ce9(p0);
			this.m000ceb(p1.Length, 4);
			for (int i = 0; i < p1.Length; i++)
			{
				this.m000ced(p1[i], i == p1.Length - 1);
			}
			this.m000cea();
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x000E3B4C File Offset: 0x000E1D4C
		private void m000ce7(string p0, Color p1)
		{
			this.m000ce7(p0, c00004d.m00009c(p1));
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000E3B5C File Offset: 0x000E1D5C
		private void m000ce7(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			this.p000277.m000cc7("\\sp");
			this.p000277.m000cc9("\\sn", p0);
			this.p000277.m000cc9("\\sv", p1);
			this.p000277.m000cc8();
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x000E3BB0 File Offset: 0x000E1DB0
		private void m000ce9(string p0)
		{
			this.p000277.m000cc7("\\sp");
			this.p000277.m000cc9("\\sn", p0);
			this.p000277.m000cc7("\\sv");
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x000E3BE4 File Offset: 0x000E1DE4
		private void m000cea()
		{
			this.p000277.m000cc8();
			this.p000277.m000cc8();
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x000E3BFC File Offset: 0x000E1DFC
		private void m000ceb(int p0, int p1)
		{
			this.p000277.m000cbf();
			this.p000277.m000006(p1);
			this.p000277.m000cc0();
			this.p000277.m000006(p0);
			this.p000277.m000cc0();
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x000E3C38 File Offset: 0x000E1E38
		private void m000cec(int p0, int p1)
		{
			this.m000ceb(p0, p1);
			this.p000277.m000ccf((short)p0);
			this.p000277.m000ccf((short)p0);
			this.p000277.m000ccf((short)p1);
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x000E3C6C File Offset: 0x000E1E6C
		private void m000ced(int p0, bool p1)
		{
			this.p000277.m000006(p0);
			if (!p1)
			{
				this.p000277.m000cc0();
			}
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x000E3C88 File Offset: 0x000E1E88
		private void m000cee(int p0, int p1, bool p2)
		{
			this.p000277.m000006("(");
			this.p000277.m000006(p0);
			this.p000277.m000006(",");
			this.p000277.m000006(p1);
			this.p000277.m000006(")");
			if (!p2)
			{
				this.p000277.m000cc0();
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000E3CEC File Offset: 0x000E1EEC
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x0400212E RID: 8494
		private c0004f0 f000129;

		// Token: 0x0400212F RID: 8495
		private bool f00177e;

		// Token: 0x04002130 RID: 8496
		private bool f00177f;

		// Token: 0x04002131 RID: 8497
		private bool f001780;

		// Token: 0x04002132 RID: 8498
		internal static bool f00000d;
	}
}
