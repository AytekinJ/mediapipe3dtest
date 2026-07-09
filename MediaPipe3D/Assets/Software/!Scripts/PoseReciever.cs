using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class Landmark
{
    public float x;
    public float y;
    public float z;
    public float visibility;
}

[System.Serializable]
public class PoseData
{
    public Landmark[] landmarks; 
}

public class PoseReciever : MonoBehaviour
{
    [Header("Performans UI")]
    public Text debugYaziMetni;

    private int unityKareSayaci = 0;
    private int mpKareSayaci = 0;
    private float zamanSayaci = 0f;
    
    private float sonUnityFps = 0f;
    private float sonMpFps = 0f;

    [Header("Sol Kol")]
    public Transform solOmuzKuresi;
    public Transform solDirsekKuresi;
    public Transform solBilekKuresi;

    [Header("Sağ Kol")]
    public Transform sagOmuzKuresi;
    public Transform sagDirsekKuresi;
    public Transform sagBilekKuresi;

    [Header("Kafa")]
    public Transform kafaKuresi;

    [Header("LineRenderer")]
    public LineRenderer solKolCizgisi;
    public LineRenderer sagKolCizgisi;

    [Header("debug")]
    public float solDirsekAcisi;
    public float sagDirsekAcisi;

    void Start()
    {
        Application.targetFrameRate = -1;
    }

    void Update()
    {
        unityKareSayaci++;
        zamanSayaci += Time.deltaTime;

        if (zamanSayaci >= 1.0f)
        {
            sonUnityFps = unityKareSayaci / zamanSayaci;
            sonMpFps = mpKareSayaci / zamanSayaci;

            if (debugYaziMetni != null)
            {
                debugYaziMetni.text = $"Unity FPS: {sonUnityFps:F0}\n" + $"MediaPipe FPS: {sonMpFps:F0}\n" + $"Left ROM: {solDirsekAcisi:F1}°\n" + $"Right ROM: {sagDirsekAcisi:F1}°";
            }

            unityKareSayaci = 0;
            mpKareSayaci = 0;
            zamanSayaci = 0f;
        }
    }
    public void ReceivePoseData(string jsonData)
    {
        mpKareSayaci++;
        PoseData data = JsonUtility.FromJson<PoseData>(jsonData);

        if (data != null && data.landmarks != null && data.landmarks.Length >= 17)
        {
            Vector3 solOmuzPos  = MediapipeToUnity(data.landmarks[11]);
            Vector3 solDirsekPos = MediapipeToUnity(data.landmarks[13]);
            Vector3 solBilekPos  = MediapipeToUnity(data.landmarks[15]);

            Vector3 sagOmuzPos  = MediapipeToUnity(data.landmarks[12]);
            Vector3 sagDirsekPos = MediapipeToUnity(data.landmarks[14]);
            Vector3 sagBilekPos  = MediapipeToUnity(data.landmarks[16]);

            Vector3 kafaPos = MediapipeToUnity(data.landmarks[0]);

            solOmuzKuresi.position = solOmuzPos;
            solDirsekKuresi.position = solDirsekPos;
            solBilekKuresi.position = solBilekPos;

            sagOmuzKuresi.position = sagOmuzPos;
            sagDirsekKuresi.position = sagDirsekPos;
            sagBilekKuresi.position = sagBilekPos;
            kafaKuresi.position = kafaPos;

            solDirsekAcisi = Vector3.Angle(solOmuzPos - solDirsekPos, solBilekPos - solDirsekPos);
            sagDirsekAcisi = Vector3.Angle(sagOmuzPos - sagDirsekPos, sagBilekPos - sagDirsekPos);

            CizgiyiGuncelle(solKolCizgisi, solOmuzPos, solDirsekPos, solBilekPos);
            CizgiyiGuncelle(sagKolCizgisi, sagOmuzPos, sagDirsekPos, sagBilekPos);

            Debug.Log($"Sol ROM: {solDirsekAcisi:F1}° | Sağ ROM: {sagDirsekAcisi:F1}°");
        }
    }

    private Vector3 MediapipeToUnity(Landmark lm)
    {
        float x = (lm.x - 0.5f) * 10f;
        float y = (lm.y - 0.5f) * -10f;
        float z = lm.z * -5f;
        return new Vector3(x, y, z);
    }

    private void CizgiyiGuncelle(LineRenderer lr, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        if (lr != null)
        {
            lr.positionCount = 3;
            lr.SetPosition(0, p1);
            lr.SetPosition(1, p2);
            lr.SetPosition(2, p3);
        }
    }

}