using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Design;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form91 : Form
    {
        public Form91()
        {
            InitializeComponent();
        }

        List<Car> cars = new List<Car>();


        public class Car
        {


            private string _make;
            private string _model;
            private int _year;

            public Car(string make, string model, int year)
            {

                _make = make;
                _model = model;
                _year = year;
            }

            public string Make
            {
                get { return _make; }
                set { _make = value; }
            }

            public string Model
            {
                get { return _model; }
                set { _model = value; }
            }

            public int Year
            {
                get { return _year; }
                set { _year = value; }
            }

            private void Form91_Load(object sender, EventArgs e)
            {


              
            }




            //6- قم بتعريف متغير من نوع List في النموذج الرئيسي ليكون عام في كل النموذج:


            //7- في حدث تحميل النموذج Form1_Load أضف الكود التالي:





            
            public class TextAndImageColumn : DataGridViewTextBoxColumn
            {
                private Image imageValue;
                private Size imageSize;
                public TextAndImageColumn()
                {
                    this.CellTemplate = new TextAndImageCell();
                }
                public override object Clone()
                {
                    TextAndImageColumn c = base.Clone() as TextAndImageColumn;
                    c.imageValue = this.imageValue;
                    c.imageSize = this.imageSize;
                    return c;
                }
                public Image Image
                {
                    get { return this.imageValue; }
                    set
                    {
                        if (this.Image != value)
                        {
                            this.imageValue = value;
                            this.imageSize = value.Size;
                            if (this.InheritedStyle != null)
                            {
                                Padding inheritedPadding = this.InheritedStyle.Padding;
                                this.DefaultCellStyle.Padding = new Padding(imageSize.Width,
                                inheritedPadding.Top, inheritedPadding.Right,
                                inheritedPadding.Bottom);
                            }
                        }
                    }
                }
                private TextAndImageCell TextAndImageCellTemplate
                {
                    get { return this.CellTemplate as TextAndImageCell; }
                }
                internal Size ImageSize
                {
                    get { return imageSize; }
                }
            }
            public class TextAndImageCell : DataGridViewTextBoxCell
            {
                private Image imageValue;
                private Size imageSize;
                public override object Clone()
                {
                    TextAndImageCell c = base.Clone() as TextAndImageCell;
                    c.imageValue = this.imageValue;
                    c.imageSize = this.imageSize;
                    return c;
                }
                public Image Image
                {
                    get
                    {
                        if (this.OwningColumn == null ||
                        this.OwningTextAndImageColumn == null)
                        {
                            return imageValue;
                        }
                        else if (this.imageValue != null)
                        {
                            return this.imageValue;
                        }
                        else
                        {
                            return this.OwningTextAndImageColumn.Image;
                        }
                    }
                    set
                    {
                        if (this.imageValue != value)
                        {
                            this.imageValue = value;
                            this.imageSize = value.Size;
                            Padding inheritedPadding = this.InheritedStyle.Padding;
                            this.Style.Padding = new Padding(imageSize.Width,
                            inheritedPadding.Top, inheritedPadding.Right,
                            inheritedPadding.Bottom);
                        }
                    }
                }
                protected override void Paint(Graphics graphics, Rectangle clipBounds,
                Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState,
                object value, object formattedValue, string errorText,
                DataGridViewCellStyle cellStyle,
                DataGridViewAdvancedBorderStyle advancedBorderStyle,
                DataGridViewPaintParts paintParts)
                {
                    // Paint the base content 
                    base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState,
                    value, formattedValue, errorText, cellStyle,
                    advancedBorderStyle, paintParts);
                    if (this.Image != null)
                    {
                        // Draw the image clipped to the cell. 
                        System.Drawing.Drawing2D.GraphicsContainer container =
                        graphics.BeginContainer();
                        graphics.SetClip(cellBounds);
                        graphics.DrawImageUnscaled(this.Image, cellBounds.Location);
                        graphics.EndContainer(container);
                    }
                }
                private TextAndImageColumn OwningTextAndImageColumn
                {
                    get { return this.OwningColumn as TextAndImageColumn; }
                }

            }

            private void Form91_Shown(object sender, EventArgs e)
            {





            }

            }

         
        }

    }