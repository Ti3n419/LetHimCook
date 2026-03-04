using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnplateSpawned;// su kien khi co dia duoc tao
    public event EventHandler OnplateRemoved;// su kien khi co dia duoc lay
    [SerializeField] private KitchenObjsSO platesKitchenObjsSO;
    private float spawnPlateTimer;
    private float spawnPlateTimerMax = 4f;
    private int plateSpawnAmount;
    private int plateSpawnAmountMax = 4;
    public int GetPlateSpawnAmount()
    {
        return plateSpawnAmount;
    }
    private void Update()
    {
        spawnPlateTimer += Time.deltaTime;
        if(spawnPlateTimer >= spawnPlateTimerMax)
        {
            spawnPlateTimer = 0f;
            if(plateSpawnAmount < plateSpawnAmountMax)
            {
                plateSpawnAmount++;
                OnplateSpawned?.Invoke(this, EventArgs.Empty);// goi su kien khi co dia duoc tao
            }   
        }
    }
    public override void Interact(PlayerCtrl player)
    {
        if (!player.HasKitchenObjs())// neu player khong cam doi tuong bep
        {
            if(plateSpawnAmount > 0)// neu con dia de lay
            {
                plateSpawnAmount--;
                KitchenObjs.SpawnKitchenObjs(platesKitchenObjsSO, player);// tao doi tuong bep moi tren player
                OnplateRemoved?.Invoke(this, EventArgs.Empty);// goi su kien khi co dia duoc lay
            }
        }
    }
}
