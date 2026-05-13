using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boid : MonoBehaviour
{
    [Header("Set Dynamically")]
    public Rigidbody rigid;

    private Neighborhood neighborhood;
   
    void Awake()
    {
        neighborhood = GetComponent<Neighborhood>();
        rigid = GetComponent<Rigidbody>();

        pos = Random.insideUnitSphere * Spawner.S.spawnRadius;
        Vector3 vel = Random.onUnitSphere * Spawner.S.velocity;
        rigid.linearVelocity = vel;

        LookAhead();

        Color randColor = Color.black;
        while(randColor.r + randColor.g + randColor.b < 1.0f)
        {
            randColor = new Color(Random.value, Random.value, Random.value);    
        }
        Renderer[] rends = gameObject.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rends)
        {
            r.material.color = randColor;
        }
        TrailRenderer tRend = GetComponent<TrailRenderer>();
        tRend.material.SetColor("_TintColor", randColor);
    }
    void LookAhead()
    {
        transform.LookAt(pos + rigid.linearVelocity);
    }

    public Vector3 pos
    {
        get{ return transform.position; }
        set{ transform.position = value; }
    }

    private void FixedUpdate()
    {
        Vector3 vel = rigid.linearVelocity;
        //предотвращение столкновений
        Vector3 velAvoid = Vector3.zero;
        Vector3 tooClosePos = neighborhood.avgClosePos;
        if(tooClosePos!= Vector3.zero)
        {
            velAvoid = pos - tooClosePos;
            velAvoid.Normalize();
            velAvoid *= Spawner.S.velocity;
        }
        //согласование скорости с соседями
        Vector3 velAlign = neighborhood.avgVel;
        if(velAlign!= Vector3.zero)
        {
            velAlign.Normalize();
            velAlign *= Spawner.S.velocity; 
        }
        // концентрация соседей
        Vector3 velCenter = neighborhood.avgPos;
        if(velCenter!= Vector3.zero)
        {
            velCenter -= transform.position;
            velCenter.Normalize();
            velCenter*=-Spawner.S.velocity;
        }
        // притяжение
        Vector3 delta = Attractor.POS - pos;
        bool attracted = (delta.magnitude > Spawner.S.attractPushDist);
        Vector3 velAttract = delta.normalized * Spawner.S.velocity;
        // применить все скорости
        if(velAvoid!= Vector3.zero)
        {
            vel = Vector3.Lerp(vel, velAvoid, Spawner.S.collAvoid * Time.fixedDeltaTime);
        }
        else
        {
            if(velAlign != Vector3.zero)
            {
                vel = Vector3.Lerp(vel, velAlign, Spawner.S.velMatching * Time.fixedDeltaTime);
            }
            if(velCenter!= Vector3.zero)
            {
                vel = Vector3.Lerp(vel, velAlign, Spawner.S.flockCentering * Time.fixedDeltaTime);
            }
            if(velAttract!= Vector3.zero)
            {
                if (attracted)
                {
                    vel = Vector3.Lerp(vel, velAttract, Spawner.S.attractPull * Time.fixedDeltaTime);
                }
                else
                {
                    vel = Vector3.Lerp(vel, velAttract, Spawner.S.attractPush * Time.fixedDeltaTime);
                }

            }
        }

        vel = vel.normalized * Spawner.S.velocity;
        rigid.linearVelocity = vel;
        LookAhead();
    }
}
