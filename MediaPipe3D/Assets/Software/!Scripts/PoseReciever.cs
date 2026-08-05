using UnityEngine;
using UnityEngine.UI;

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

    private Vector3 hedefKafaPos, hedefSolOmuzPos, hedefSagOmuzPos, hedefSolDirsekPos, hedefSagDirsekPos, hedefSolBilekPos, hedefSagBilekPos;

    [Header("debug")]
    public float lerpHizi = 15f;
    public float solDirsekAcisi;
    public float sagDirsekAcisi;

    [Header("Kararlılık (WebGL / düşük FPS için)")]
    [Tooltip("Bir karede bir küre en fazla bu kadar birim hareket edebilir. Düşük FPS'te 'ışınlanma' bug'ını önler.")]
    public float maksimumHareketHizi = 25f; // birim / saniye
    [Tooltip("Tek bir karede Time.deltaTime bu değerden büyük olamaz (fps çöküşü sırasında dev sıçramaları engeller).")]
    public float maksimumDeltaTime = 0.05f;
    [Tooltip("Hedef frame rate. WebGL'de MediaPipe ile aynı thread'i paylaştığı için sınırsız bırakmak genelde zararlı.")]
    public int hedefKareHizi = 30;

    // İlk MediaPipe verisi gelene kadar hiçbir şeyi hareket ettirme
    private bool ilkVeriAlindiMi = false;

    void Start()
    {
        Application.targetFrameRate = hedefKareHizi;

        // Küreleri, ilk veri gelene kadar oldukları yerde sabit tutmak için
        // hedef pozisyonları mevcut (Editor'de/Inspector'da ayarlanan) pozisyonlarıyla eşitliyoruz.
        // Böylece Start()'ta origin'e doğru çekilme olmuyor.
        hedefKafaPos = kafaKuresi.localPosition;
        hedefSolOmuzPos = solOmuzKuresi.localPosition;
        hedefSagOmuzPos = sagOmuzKuresi.localPosition;
        hedefSolDirsekPos = solDirsekKuresi.localPosition;
        hedefSagDirsekPos = sagDirsekKuresi.localPosition;
        hedefSolBilekPos = solBilekKuresi.localPosition;
        hedefSagBilekPos = sagBilekKuresi.localPosition;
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

        // İlk MediaPipe verisi gelmeden hiçbir küreyi hareket ettirme.
        if (!ilkVeriAlindiMi) return;

        float guvenliDeltaTime = Mathf.Min(Time.deltaTime, maksimumDeltaTime);
        float adimMesafesi = maksimumHareketHizi * guvenliDeltaTime;

        // Ek olarak Lerp ile yumuşaklık koruyoruz, ama MoveTowards ile "tam hedefe anında zıplama" riskini kırpıyoruz.
        kafaKuresi.localPosition = YumusakTasi(kafaKuresi.localPosition, hedefKafaPos, guvenliDeltaTime, adimMesafesi);
        solOmuzKuresi.localPosition = YumusakTasi(solOmuzKuresi.localPosition, hedefSolOmuzPos, guvenliDeltaTime, adimMesafesi);
        solDirsekKuresi.localPosition = YumusakTasi(solDirsekKuresi.localPosition, hedefSolDirsekPos, guvenliDeltaTime, adimMesafesi);
        solBilekKuresi.localPosition = YumusakTasi(solBilekKuresi.localPosition, hedefSolBilekPos, guvenliDeltaTime, adimMesafesi);

        sagOmuzKuresi.localPosition = YumusakTasi(sagOmuzKuresi.localPosition, hedefSagOmuzPos, guvenliDeltaTime, adimMesafesi);
        sagDirsekKuresi.localPosition = YumusakTasi(sagDirsekKuresi.localPosition, hedefSagDirsekPos, guvenliDeltaTime, adimMesafesi);
        sagBilekKuresi.localPosition = YumusakTasi(sagBilekKuresi.localPosition, hedefSagBilekPos, guvenliDeltaTime, adimMesafesi);

        CizgiyiGuncelle(solKolCizgisi, solOmuzKuresi.localPosition, solDirsekKuresi.localPosition, solBilekKuresi.localPosition);
        CizgiyiGuncelle(sagKolCizgisi, sagOmuzKuresi.localPosition, sagDirsekKuresi.localPosition, sagBilekKuresi.localPosition);
    }

    /// <summary>
    /// Lerp'in "kırpılmış" hali: yumuşak yaklaşır ama tek karede adimMesafesi'nden fazla gidemez.
    /// Böylece düşük FPS anında küre eski konumdan yeni konuma ışınlanmak yerine, en azından
    /// gözle görülür şekilde (birden fazla kare boyunca) hareket eder.
    /// </summary>
    private Vector3 YumusakTasi(Vector3 mevcut, Vector3 hedef, float deltaTime, float adimMesafesi)
    {
        Vector3 lerpSonucu = Vector3.Lerp(mevcut, hedef, deltaTime * lerpHizi);
        return Vector3.MoveTowards(mevcut, lerpSonucu, adimMesafesi);
    }

    public void ReceivePoseData(string rawData)
    {
        mpKareSayaci++;
        ilkVeriAlindiMi = true;

        string[] points = rawData.Split('|');
        if (points.Length >= 7)
        {
            hedefKafaPos      = ParseToUnity(points[0]);
            hedefSolOmuzPos   = ParseToUnity(points[1]);
            hedefSagOmuzPos   = ParseToUnity(points[2]);
            hedefSolDirsekPos = ParseToUnity(points[3]);
            hedefSagDirsekPos = ParseToUnity(points[4]);
            hedefSolBilekPos  = ParseToUnity(points[5]);
            hedefSagBilekPos  = ParseToUnity(points[6]);

            Vector3 solOmuz2D = new Vector3(hedefSolOmuzPos.x, hedefSolOmuzPos.y, 0);
            Vector3 solDirsek2D = new Vector3(hedefSolDirsekPos.x, hedefSolDirsekPos.y, 0);
            Vector3 solBilek2D = new Vector3(hedefSolBilekPos.x, hedefSolBilekPos.y, 0);

            Vector3 sagOmuz2D = new Vector3(hedefSagOmuzPos.x, hedefSagOmuzPos.y, 0);
            Vector3 sagDirsek2D = new Vector3(hedefSagDirsekPos.x, hedefSagDirsekPos.y, 0);
            Vector3 sagBilek2D = new Vector3(hedefSagBilekPos.x, hedefSagBilekPos.y, 0);

            solDirsekAcisi = Vector3.Angle(solOmuz2D - solDirsek2D, solBilek2D - solDirsek2D);
            sagDirsekAcisi = Vector3.Angle(sagOmuz2D - sagDirsek2D, sagBilek2D - sagDirsek2D);
        }
    }

    private Vector3 ParseToUnity(string data)
    {
        string[] coords = data.Split(',');
        float x = (float.Parse(coords[0], System.Globalization.CultureInfo.InvariantCulture) - 0.5f) * 10f;
        float y = (float.Parse(coords[1], System.Globalization.CultureInfo.InvariantCulture) - 0.5f) * -10f;
        float z = float.Parse(coords[2], System.Globalization.CultureInfo.InvariantCulture) * -1.5f;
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