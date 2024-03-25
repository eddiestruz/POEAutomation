using ImageProcessing.ImagesConfig.Abstactrion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessing.ImagesConfig
{
    public class ConfigurationResolutionFactory
    {
        const string ResolutionName = "1920";

        static IImageConfigurationResolution m_ImageConfigurationResolution;


        public static IImageConfigurationResolution GetInstance(string resolutionName = null)
        {
            if (m_ImageConfigurationResolution == null)
                m_ImageConfigurationResolution = Create(resolutionName?? ResolutionName);

            return m_ImageConfigurationResolution;
        }

        private static IImageConfigurationResolution Create(string name)
        {
            switch (name)
            {
                case "4k":
                    m_ImageConfigurationResolution = new Configuration4k();
                    return m_ImageConfigurationResolution;

                case "1680":
                    m_ImageConfigurationResolution = new Configuration1680();
                    return m_ImageConfigurationResolution;

                case "1920":
                    m_ImageConfigurationResolution = new Configuration1920();
                    return m_ImageConfigurationResolution;

                case "1920Window":
                    m_ImageConfigurationResolution = new Configuration1920Window();
                    return m_ImageConfigurationResolution;

                default:
                    m_ImageConfigurationResolution = new Configuration4k();
                    return m_ImageConfigurationResolution;
            }
        }
    }
}
