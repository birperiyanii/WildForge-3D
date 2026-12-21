using System.Collections.Generic;
using UnityEngine;
using WildForge.World;

namespace WildForge.UI
{
    // Render actual 3D geometry once per item into a transparent inventory thumbnail.
    public sealed class ItemModelIcon : MonoBehaviour
    {
        const int IconLayer = 31;
        readonly Dictionary<string, RenderTexture> cache = new();
        Camera iconCamera;
        Material material;
        GameObject stage;

        public Texture Get(string id)
        {
            if (cache.TryGetValue(id,out var existing)) return existing;
            if (iconCamera == null) Initialize();
            var root = new GameObject("Icon_"+id);
            root.transform.SetParent(stage.transform,false);
            if (!ItemVisuals.Build(root.transform,id,material)) WorldVisualFactory.Build(root.transform,id,new Vector3(1.4f,1.4f,1.4f),
                id=="wood" ? new Color(.45f,.27f,.12f) : new Color(.48f,.50f,.52f),material);
            foreach(var t in root.GetComponentsInChildren<Transform>()) t.gameObject.layer=IconLayer;
            var target=new RenderTexture(96,96,16,RenderTextureFormat.ARGB32) { name="ItemIcon_"+id };
            target.Create();
            iconCamera.targetTexture=target;
            iconCamera.Render();
            iconCamera.targetTexture=null;
            root.SetActive(false);
            Destroy(root);
            cache[id]=target;
            return target;
        }

        void Initialize()
        {
            stage=new GameObject("IconRenderStage");
            stage.transform.SetParent(transform,false);
            stage.transform.position=new Vector3(0,-10000,0);
            var cameraObject=new GameObject("IconCamera");
            cameraObject.transform.SetParent(stage.transform,false);
            cameraObject.transform.localPosition=new Vector3(2,1.6f,-2);
            cameraObject.transform.LookAt(stage.transform.position);
            iconCamera=cameraObject.AddComponent<Camera>();
            iconCamera.enabled=false;
            iconCamera.orthographic=true;
            iconCamera.orthographicSize=1.5f;
            iconCamera.nearClipPlane=.1f;
            iconCamera.farClipPlane=20;
            iconCamera.clearFlags=CameraClearFlags.SolidColor;
            iconCamera.backgroundColor=Color.clear;
            iconCamera.cullingMask=1<<IconLayer;
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Standard");
            material=new Material(shader);
            var lightObject=new GameObject("IconLight");
            lightObject.transform.SetParent(stage.transform,false);
            lightObject.transform.rotation=Quaternion.Euler(45,-35,0);
            var light=lightObject.AddComponent<Light>();
            light.type=LightType.Directional;
            light.intensity=1.2f;
            light.cullingMask=1<<IconLayer;
        }

        void OnDestroy()
        {
            foreach(var target in cache.Values) { target.Release(); Destroy(target); }
            if(material!=null) Destroy(material);
            if(stage!=null) Destroy(stage);
        }
    }
}
