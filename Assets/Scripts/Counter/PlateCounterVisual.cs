using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCounterVisual : MonoBehaviour
{
    [SerializeField] private Transform counterTopPoint;
    [SerializeField] private Transform plateVisualPrefab;
    [SerializeField] private PlatesCounter platesCounter;
    private List<GameObject> plateVisualGameObjectList;
    void Start()
    {
        plateVisualGameObjectList = new List<GameObject>();
        platesCounter.OnplateSpawned += PlatesCounter_OnplateSpawned;// dang ky su kien khi co dia duoc tao
        platesCounter.OnplateRemoved += PlatesCounter_OnplateRemoved;// dang ky su kien khi co dia duoc lay

        // Khoi tao visuals neu PlatesCounter da co som mot so dia
        int existing = platesCounter.GetPlateSpawnAmount();
        for(int i = 0; i < existing; i++)
        {
            PlatesCounter_OnplateSpawned(this, System.EventArgs.Empty);
        }
    }
    
    private void PlatesCounter_OnplateSpawned(object sender, System.EventArgs e)// xu ly su kien khi co dia duoc tao
    {
        // Lấy từ pool, set parent và reset transform để tránh giữ trạng thái cũ
        GameObject plateVisualGO = PoolManager.Instance.GetFromPool(plateVisualPrefab.gameObject);
        plateVisualGO.transform.SetParent(counterTopPoint);
        float plateOffset = .1f;
        plateVisualGO.transform.localPosition = new Vector3(0, plateOffset * plateVisualGameObjectList.Count, 0);
        plateVisualGO.transform.localRotation = Quaternion.identity;
        plateVisualGO.transform.localScale = Vector3.one;
        plateVisualGameObjectList.Add(plateVisualGO);
    }
    private void PlatesCounter_OnplateRemoved(object sender, System.EventArgs e)// xu ly su kien khi co dia duoc lay
    {
        if(plateVisualGameObjectList.Count > 0)
        {
            GameObject plateVisualGameObject = plateVisualGameObjectList[plateVisualGameObjectList.Count - 1];// lay doi tuong dia cuoi cung
            plateVisualGameObjectList.RemoveAt(plateVisualGameObjectList.Count - 1);// xoa doi tuong dia cuoi cung khoi danh sach
            //Destroy(plateVisualGameObject);
            plateVisualGameObject.SetActive(false);
        }
    }
}
