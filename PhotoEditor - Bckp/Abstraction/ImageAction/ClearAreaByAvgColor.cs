//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace PhotoEditor.Abstraction
//{
//    internal class ClearAreaByAvgColor : ImageActionBase, IAction
//    {
//        bool IsDown;

//        public override List<Color> SelectedColors { get; set; }
//        public override List<Point> SelectedPoint { get => colorService.selectionPoints; }

//        public ClearAreaByAvgColor(ColorService colorService) : base(colorService)
//        {
//        }
        
//        public override void OnClick(MouseEventArgs e)
//        {
//            IsDown = true;

//            Point point = new Point(e.X, e.Y);
//            colorService.selectionPoints.Add(point);
//        }

//        public override void OnRaise(MouseEventArgs e)
//        {
//            IsDown = false;
//        }

//        public override void OnMove(Graphics graphics, MouseEventArgs e)
//        {
//            if (IsDown)
//            {
//                Point point = new Point(e.X, e.Y);
//                Pen pencil = new Pen(Color.BlueViolet);

//                var selectionPoints = colorService.selectionPoints;

//                if (selectionPoints.Count > 1)
//                {
//                    graphics.DrawLine(pencil, selectionPoints[selectionPoints.Count - 1], point);
//                }

//                selectionPoints.Add(point);
//            }
//        }

//        public override void RestartPoints()
//        {
//            colorService.selectionPoints = new List<Point>();
//        }

//        public override void Clear(Graphics graphics)
//        {
//            colorService.ClearSelection();
//        }
//    }
//}
