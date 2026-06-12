using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dome01
{
    public partial class Form1 : Form
    {
        HObject iamge;
        string path;
        string text;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialog.FileName;
                HOperatorSet.ReadImage(out iamge, path);

                HOperatorSet.GetImageSize(iamge, out HTuple width, out HTuple height);
                HOperatorSet.SetPart(hSmartWindowControl1.HalconWindow, 0, 0, height - 1, width - 1);

                this.hSmartWindowControl1.HalconWindow.DispObj(iamge);
                
            }
            HOperatorSet.ClearWindow(this.hSmartWindowControl2.HalconWindow);
            this.textBox1.Text = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {


            HObject[] OTemp = new HObject[20];
            HObject ho_Image, ho_ImageRotate, ho_ImageEmphasize;
            HObject ho_ImageMedian, ho_r, ho_g, ho_b, ho_h, ho_s, ho_v;
            HObject ho_Region, ho_RegionOpening, ho_ConnectedRegions;
            HObject ho_SelectedRegions, ho_RegionDilation, ho_RegionFillUp;
            HObject ho_RegionUnion0, ho_ConnectedRegions5, ho_RegionTrans;
            HObject ho_ROI, ho_ObjectSelected = null, ho_RegionErosion = null;
            HObject ho_ImageReduced = null, ho_Region1 = null, ho_ConnectedRegions1 = null;
            HObject ho_SelectedRegions1 = null, ho_RegionDilation1 = null;
            HObject ho_RegionUnion = null, ho_ConnectedRegions2 = null;
            HObject ho_RegionIntersection = null, ho_SortedRegions = null;
            HObject ho_ROI2 = null, ho_ImageReduced1 = null, ho_Region2 = null;
            HObject ho_ConnectedRegions3 = null, ho_RegionDilation2 = null;
            HObject ho_RegionUnion1 = null, ho_ConnectedRegions4 = null;
            HObject ho_RegionIntersection1 = null, ho_SortedRegions1 = null;
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_WindowHandle = new HTuple(), hv_OrientationAngle = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_Number = new HTuple();
            HTuple hv_i = new HTuple(), hv_Value1 = new HTuple(), hv_Value2 = new HTuple();
            HTuple hv_a = new HTuple(), hv_Number1 = new HTuple();
            HTuple hv_OCRHandle = new HTuple(), hv_Class = new HTuple();
            HTuple hv_Confidence = new HTuple(), hv_UsedThreshold1 = new HTuple();
            HTuple hv_OCRHandle1 = new HTuple(), hv_Class1 = new HTuple();
            HTuple hv_Confidence1 = new HTuple();
            HTuple hv_I = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ImageRotate);
            HOperatorSet.GenEmptyObj(out ho_ImageEmphasize);
            HOperatorSet.GenEmptyObj(out ho_ImageMedian);
            HOperatorSet.GenEmptyObj(out ho_r);
            HOperatorSet.GenEmptyObj(out ho_g);
            HOperatorSet.GenEmptyObj(out ho_b);
            HOperatorSet.GenEmptyObj(out ho_h);
            HOperatorSet.GenEmptyObj(out ho_s);
            HOperatorSet.GenEmptyObj(out ho_v);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion0);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions5);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_ROI);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            HOperatorSet.GenEmptyObj(out ho_RegionErosion);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation1);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions);
            HOperatorSet.GenEmptyObj(out ho_ROI2);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation2);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection1);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions1);

            ho_Image.Dispose();
            HOperatorSet.ReadImage(out ho_Image, path);
            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
            HOperatorSet.SetWindowAttr("background_color", "black");
            //HOperatorSet.OpenWindow(0, 0, 512, 512, 0, "visible", "", out hv_WindowHandle);
            //HDevWindowStack.Push(hv_WindowHandle);
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_Image, HDevWindowStack.GetActive());
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_OrientationAngle.Dispose();
                HOperatorSet.TextLineOrientation(ho_Image, ho_Image, 50, (new HTuple(-50)).TupleRad()
                    , (new HTuple(50)).TupleRad(), out hv_OrientationAngle);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_ImageRotate.Dispose();
                HOperatorSet.RotateImage(ho_Image, out ho_ImageRotate, ((-hv_OrientationAngle) / ((new HTuple(180)).TupleRad()
                    )) * 180, "constant");
            }
            ho_ImageEmphasize.Dispose();
            HOperatorSet.Emphasize(ho_ImageRotate, out ho_ImageEmphasize, 7, 7, 1);
            ho_ImageMedian.Dispose();
            HOperatorSet.MedianImage(ho_ImageEmphasize, out ho_ImageMedian, "circle", 5.5,
                "mirrored");

            ho_r.Dispose(); ho_g.Dispose(); ho_b.Dispose();
            HOperatorSet.Decompose3(ho_ImageEmphasize, out ho_r, out ho_g, out ho_b);
            ho_h.Dispose(); ho_s.Dispose(); ho_v.Dispose();
            HOperatorSet.TransFromRgb(ho_r, ho_g, ho_b, out ho_h, out ho_s, out ho_v, "hsv");

            ho_Region.Dispose(); hv_UsedThreshold.Dispose();
            HOperatorSet.BinaryThreshold(ho_s, out ho_Region, "max_separability", "light",
                out hv_UsedThreshold);
            ho_RegionOpening.Dispose();
            HOperatorSet.OpeningCircle(ho_Region, out ho_RegionOpening, 2);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
            ho_SelectedRegions.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, ((new HTuple("area")).TupleConcat(
                "rectangularity")).TupleConcat("row"), "and", ((new HTuple(32000)).TupleConcat(
                0.4)).TupleConcat(0), ((new HTuple(350000)).TupleConcat(1)).TupleConcat(2780));

            ho_RegionDilation.Dispose();
            HOperatorSet.DilationCircle(ho_SelectedRegions, out ho_RegionDilation, 8);
            ho_RegionFillUp.Dispose();
            HOperatorSet.FillUp(ho_RegionDilation, out ho_RegionFillUp);
            ho_RegionUnion0.Dispose();
            HOperatorSet.Union1(ho_RegionFillUp, out ho_RegionUnion0);
            ho_ConnectedRegions5.Dispose();
            HOperatorSet.Connection(ho_RegionUnion0, out ho_ConnectedRegions5);
            ho_RegionTrans.Dispose();
            HOperatorSet.ShapeTrans(ho_ConnectedRegions5, out ho_RegionTrans, "rectangle2");

            hv_Number.Dispose();
            HOperatorSet.CountObj(ho_RegionTrans, out hv_Number);
            ho_ROI.Dispose();
            HOperatorSet.GenEmptyObj(out ho_ROI);

            HTuple end_val30 = hv_Number;
            HTuple step_val30 = 1;
            for (hv_i = 1; hv_i.Continue(end_val30, step_val30); hv_i = hv_i.TupleAdd(step_val30))
            {
                ho_ObjectSelected.Dispose();
                HOperatorSet.SelectObj(ho_RegionTrans, out ho_ObjectSelected, hv_i);
                hv_Value1.Dispose();
                HOperatorSet.RegionFeatures(ho_ObjectSelected, "rect2_len1", out hv_Value1);
                hv_Value2.Dispose();
                HOperatorSet.RegionFeatures(ho_ObjectSelected, "rect2_len2", out hv_Value2);
                hv_a.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_a = hv_Value1 / hv_Value2;
                }
                if ((int)((new HTuple(hv_a.TupleGreater(2.8))).TupleAnd(new HTuple(hv_a.TupleLess(
                    4.3)))) != 0)
                {
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ROI, ho_ObjectSelected, out ExpTmpOutVar_0);
                        ho_ROI.Dispose();
                        ho_ROI = ExpTmpOutVar_0;
                    }
                }
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_ROI, out hv_Number1);
            }

            if ((int)(new HTuple(hv_Number1.TupleEqual(1))) != 0)
            {
                ho_RegionErosion.Dispose();
                HOperatorSet.ErosionRectangle1(ho_ROI, out ho_RegionErosion, 80, 80);
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageMedian, ho_RegionErosion, out ho_ImageReduced
                    );
                ho_Region1.Dispose(); hv_UsedThreshold.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced, out ho_Region1, "max_separability",
                    "light", out hv_UsedThreshold);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "area",
                    "and", 500, 99999);
                ho_RegionDilation1.Dispose();
                HOperatorSet.DilationCircle(ho_SelectedRegions1, out ho_RegionDilation1, 8);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_RegionDilation1, out ho_RegionUnion);
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_RegionUnion, out ho_ConnectedRegions2);
                ho_RegionIntersection.Dispose();
                HOperatorSet.Intersection(ho_ConnectedRegions2, ho_SelectedRegions1, out ho_RegionIntersection
                    );

                ho_SortedRegions.Dispose();
                HOperatorSet.SortRegion(ho_RegionIntersection, out ho_SortedRegions, "first_point",
                    "true", "column");
                hv_OCRHandle.Dispose();
                HOperatorSet.ReadOcrClassMlp("charact.omc", out hv_OCRHandle);
                hv_Class.Dispose(); hv_Confidence.Dispose();
                HOperatorSet.DoOcrMultiClassMlp(ho_SortedRegions, ho_ImageReduced, hv_OCRHandle,
                    out hv_Class, out hv_Confidence);
                int len = hv_Class.TupleLength();  // 预先获取长度
                var sb = new StringBuilder();
                for (int i = 0; i < len; i++)
                {
                    sb.Append(hv_Class.TupleSelect(i).ToString());
                }
                text = sb.ToString();
            }
            else
            {
                ho_ROI2.Dispose();
                HOperatorSet.SelectShape(ho_ROI, out ho_ROI2, "area", "and", 110000, 340000);
                ho_RegionErosion.Dispose();
                HOperatorSet.ErosionRectangle1(ho_ROI2, out ho_RegionErosion, 80, 120);
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageMedian, ho_RegionErosion, out ho_ImageReduced
                    );
                ho_Region1.Dispose(); hv_UsedThreshold1.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced, out ho_Region1, "max_separability",
                    "light", out hv_UsedThreshold1);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, (new HTuple("contlength")).TupleConcat(
                    "area"), "and", (new HTuple(105)).TupleConcat(600), (new HTuple(150000)).TupleConcat(
                    100000));
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationCircle(ho_SelectedRegions1, out ho_RegionDilation, 8);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_RegionDilation, out ho_RegionUnion);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_RegionUnion, out ho_ConnectedRegions3);
                ho_RegionIntersection.Dispose();
                HOperatorSet.Intersection(ho_ConnectedRegions3, ho_SelectedRegions1, out ho_RegionIntersection
                    );

                ho_SortedRegions.Dispose();
                HOperatorSet.SortRegion(ho_RegionIntersection, out ho_SortedRegions, "first_point",
                    "true", "column");
                hv_OCRHandle1.Dispose();
                HOperatorSet.ReadOcrClassMlp("C:/Users/qing/Desktop/车牌训练资料/charact.omc",
                    out hv_OCRHandle1);
                hv_Class.Dispose(); hv_Confidence.Dispose();
                HOperatorSet.DoOcrMultiClassMlp(ho_SortedRegions, ho_ImageReduced, hv_OCRHandle1,
                    out hv_Class, out hv_Confidence);


                int len = hv_Class.TupleLength();  // 预先获取长度
                var sb = new StringBuilder();

                for (int i = 0; i < len; i++)
                {
                    sb.Append(hv_Class.TupleSelect(i).ToString());
                }
                text = sb.ToString();

            }

            if (ho_ImageReduced != null)
            {
                HOperatorSet.GetImageSize(ho_ImageReduced, out HTuple width, out HTuple height);
                HOperatorSet.SetPart(this.hSmartWindowControl2.HalconWindow, 0, 0, height - 1, width - 1);
                HOperatorSet.DispObj(ho_ImageReduced, this.hSmartWindowControl2.HalconWindow);
            }
            else
            {
                // 输出未检测到车牌，例如在窗口上用文本显示
                HOperatorSet.ClearWindow(this.hSmartWindowControl2.HalconWindow);
                HOperatorSet.SetColor(this.hSmartWindowControl2.HalconWindow, "red");
                HOperatorSet.DispText(this.hSmartWindowControl2.HalconWindow, "未检测到车牌",
                    "window", 100, 100, "black", new HTuple(), new HTuple());
            }
            //HOperatorSet.ClearWindow(this.hSmartWindowControl2.HalconWindow);
            //HOperatorSet.GetImageSize(ho_ImageReduced, out HTuple width, out HTuple height);
            //HOperatorSet.SetPart(this.hSmartWindowControl2.HalconWindow, 0, 0, height - 1, width - 1);
            //HOperatorSet.DispObj(ho_ImageReduced, this.hSmartWindowControl2.HalconWindow);


            ho_Image.Dispose();
            ho_ImageRotate.Dispose();
            ho_ImageEmphasize.Dispose();
            ho_ImageMedian.Dispose();
            ho_r.Dispose();
            ho_g.Dispose();
            ho_b.Dispose();
            ho_h.Dispose();
            ho_s.Dispose();
            ho_v.Dispose();
            ho_Region.Dispose();
            ho_RegionOpening.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_RegionDilation.Dispose();
            ho_RegionFillUp.Dispose();
            ho_RegionUnion0.Dispose();
            ho_ConnectedRegions5.Dispose();
            ho_RegionTrans.Dispose();
            ho_ROI.Dispose();
            ho_ObjectSelected.Dispose();
            ho_RegionErosion.Dispose();
            ho_ImageReduced.Dispose();
            ho_Region1.Dispose();
            ho_ConnectedRegions1.Dispose();
            ho_SelectedRegions1.Dispose();
            ho_RegionDilation1.Dispose();
            ho_RegionUnion.Dispose();
            ho_ConnectedRegions2.Dispose();
            ho_RegionIntersection.Dispose();
            ho_SortedRegions.Dispose();
            ho_ROI2.Dispose();
            ho_ImageReduced1.Dispose();
            ho_Region2.Dispose();
            ho_ConnectedRegions3.Dispose();
            ho_RegionDilation2.Dispose();
            ho_RegionUnion1.Dispose();
            ho_ConnectedRegions4.Dispose();
            ho_RegionIntersection1.Dispose();
            ho_SortedRegions1.Dispose();

            hv_Width.Dispose(); 

            hv_Height.Dispose();
            hv_WindowHandle.Dispose();
            hv_OrientationAngle.Dispose();
            hv_UsedThreshold.Dispose();
            hv_Number.Dispose();
            hv_i.Dispose();
            hv_Value1.Dispose();
            hv_Value2.Dispose();
            hv_a.Dispose();
            hv_Number1.Dispose();
            hv_OCRHandle.Dispose();
            hv_Class.Dispose();
            hv_Confidence.Dispose();
            hv_UsedThreshold1.Dispose();
            hv_OCRHandle1.Dispose();
            hv_Class1.Dispose();
            hv_Confidence1.Dispose();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = text;
        }

    
    }

}
