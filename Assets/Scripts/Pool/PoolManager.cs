using System.Collections.Generic;
using UnityEngine;

public class PoolManager :MonoBehaviour
{
    public int poolLength=20;
    public int startPoolLength=20;
    public GameObject startObject;
    public List<GameObject> poolList=new List<GameObject>();
    public List<GameObject> prefabList=new List<GameObject>();
    public GameObject PlayerObject;
    //定义玩家和地块之间的距离
    public float getDistance=20f;
    public float setDistance=20f;
   
    void Start()
    {
        initializePool();
    }

    void Update()
    {
        GetPool();
        SetPool();
    }
    public void initializePool()
    {
        CreatePool();
        for(int i=0;i<poolList.Count;i++)
        {
            poolList[i].SetActive(false);
            poolList[i].transform.position=startObject.transform.position+new Vector3(0,0,startPoolLength+i*poolLength);
            Debug.Log("地块初始化完成");
        }
    }

    public void CreatePool()
    {
        for(int i=0;i<prefabList.Count;i++)
        {
            
             GameObject obj=Instantiate(prefabList[i]);
             poolList.Add(obj);
        }

            
    }
    public void GetPool()
    {
        for(int i = 0; i < poolList.Count; i++)
        {
            float distanceZ=poolList[i].transform.position.z-PlayerObject.transform.position.z;
            if (distanceZ >=0&&distanceZ <= getDistance)
            {
                 poolList[i].SetActive(true);
                 Debug.Log("地块"+poolList[i]+"被激活");
            }
        }
    }
    
    public void SetPool()
    {
        for(int i = 0; i < poolList.Count; i++)
        {
            float distanceZ=PlayerObject.transform.position.z-poolList[i].transform.position.z;
            if (distanceZ >= setDistance)
            {
                 poolList[i].SetActive(false);
                 poolList[i].transform.position+=new Vector3(0,0,poolLength*poolList.Count);
                  Debug.Log("地块"+poolList[i]+"被隐藏");
            }
        }
    }
}
