using UnityEngine;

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
        Application.targetFrameRate = 60;
    }
    public void ReceivePoseData(string jsonData)
    {
        PoseData data = JsonUtility.FromJson<PoseData>(jsonData);

        if (data != null && data.landmarks != null && data.landmarks.Length >= 17)
        {
            Vector3 solOmuzPos  = MediapipeToUnity(data.landmarks[11]);
            Vector3 solDirsekPos = MediapipeToUnity(data.landmarks[13]);
            Vector3 solBilekPos  = MediapipeToUnity(data.landmarks[15]);

            Vector3 sagOmuzPos  = MediapipeToUnity(data.landmarks[12]);
            Vector3 sagDirsekPos = MediapipeToUnity(data.landmarks[14]);
            Vector3 sagBilekPos  = MediapipeToUnity(data.landmarks[16]);

            Vector3 kafaPos      = MediapipeToUnity(data.landmarks[0]);

            if (solOmuzKuresi != null) solOmuzKuresi.position = solOmuzPos;
            if (solDirsekKuresi != null) solDirsekKuresi.position = solDirsekPos;
            if (solBilekKuresi != null) solBilekKuresi.position = solBilekPos;

            if (sagOmuzKuresi != null) sagOmuzKuresi.position = sagOmuzPos;
            if (sagDirsekKuresi != null) sagDirsekKuresi.position = sagDirsekPos;
            if (sagBilekKuresi != null) sagBilekKuresi.position = sagBilekPos;
            if (kafaKuresi != null) kafaKuresi.position = kafaPos;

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