using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.VideoRecorder
{
    public class SnapRecordExample
    {
        public static void InitStartRecordAndStopRecord()
        {
            var VideoFileName = "out.avi";
            var m_Recorder = new Recorder(new RecorderParams(VideoFileName, 10, 70));
            m_Recorder.StartRecording();
            Thread.Sleep(1000);
            m_Recorder.StopRecording();
        }
    }
}
