using UnityEngine;
using UnityEngine.Rendering;

namespace HomeSandbox
{
    // Own global lighting only while this map is visible, including menu/map transitions.
    public sealed class CondoNightLighting : MonoBehaviour
    {
        Material nightSky,previousSky;
        AmbientMode previousAmbient;
        Color previousSkyColor,previousEquator,previousGround,previousFogColor;
        float previousReflection,previousFogDensity;
        FogMode previousFogMode;
        bool previousFog,initialized,applied;
        Light sun;
        float previousSunIntensity;
        Color previousSunColor;
        Light[] interiorLights;
        float[] interiorIntensity;
        LightRenderMode[] interiorMode;

        public void Initialize()
        {
            if(initialized)return;
            nightSky=new Material(Resources.Load<Shader>("CondoNightSky")){name="Condo night sky"};
            sun=RenderSettings.sun;
            if(!sun)foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if(light.type==LightType.Directional){sun=light;break;}
            var ceiling=transform.parent.GetComponentInChildren<RoomCeiling>();
            interiorLights=ceiling?ceiling.GetComponentsInChildren<Light>():new Light[0];
            interiorIntensity=new float[interiorLights.Length];interiorMode=new LightRenderMode[interiorLights.Length];
            initialized=true;
            if(isActiveAndEnabled)Apply();
        }
        void OnEnable(){if(initialized)Apply();}
        void Apply()
        {
            if(applied)return;
            previousSky=RenderSettings.skybox;previousAmbient=RenderSettings.ambientMode;
            previousSkyColor=RenderSettings.ambientSkyColor;previousEquator=RenderSettings.ambientEquatorColor;previousGround=RenderSettings.ambientGroundColor;
            previousReflection=RenderSettings.reflectionIntensity;previousFog=RenderSettings.fog;previousFogColor=RenderSettings.fogColor;
            previousFogMode=RenderSettings.fogMode;previousFogDensity=RenderSettings.fogDensity;
            if(sun){previousSunIntensity=sun.intensity;previousSunColor=sun.color;sun.intensity=.12f;sun.color=new Color(.55f,.67f,1);}
            for(int i=0;i<interiorLights.Length;i++)if(interiorLights[i])
            {
                interiorIntensity[i]=interiorLights[i].intensity;interiorMode[i]=interiorLights[i].renderMode;
                interiorLights[i].intensity=interiorIntensity[i]*2.5f;interiorLights[i].renderMode=LightRenderMode.ForcePixel;
            }
            RenderSettings.skybox=nightSky;RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.13f,.16f,.24f);RenderSettings.ambientEquatorColor=new Color(.09f,.10f,.14f);RenderSettings.ambientGroundColor=new Color(.045f,.045f,.06f);
            RenderSettings.reflectionIntensity=.2f;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogColor=new Color(.045f,.028f,.039f);RenderSettings.fogDensity=.0035f;
            applied=true;
        }
        void OnDisable()
        {
            if(!applied)return;
            RenderSettings.skybox=previousSky;RenderSettings.ambientMode=previousAmbient;
            RenderSettings.ambientSkyColor=previousSkyColor;RenderSettings.ambientEquatorColor=previousEquator;RenderSettings.ambientGroundColor=previousGround;
            RenderSettings.reflectionIntensity=previousReflection;RenderSettings.fog=previousFog;RenderSettings.fogColor=previousFogColor;
            RenderSettings.fogMode=previousFogMode;RenderSettings.fogDensity=previousFogDensity;
            if(sun){sun.intensity=previousSunIntensity;sun.color=previousSunColor;}
            for(int i=0;i<interiorLights.Length;i++)if(interiorLights[i])
            {interiorLights[i].intensity=interiorIntensity[i];interiorLights[i].renderMode=interiorMode[i];}
            applied=false;
        }
        void OnDestroy(){if(nightSky)Destroy(nightSky);}
    }
}
