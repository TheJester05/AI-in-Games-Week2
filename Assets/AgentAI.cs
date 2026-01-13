using UnityEngine;
using UnityEngine.AI;

public class AgentAI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private NavMeshAgent agent;

    public Transform pointA,pointB;

    public bool destinationReached;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        //makes the agent go to destination(vector3)
        agent.SetDestination(pointA.position);
        destinationReached = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            //checks velocity of our agent
            if (agent.velocity.sqrMagnitude == 0)
            {
                //checks if agent has no path
                if(!agent.hasPath)
                {
                    //checks if ai has next destination
                    if (!agent.pathPending)
                    {
                     destinationReached = !destinationReached;
                        if (destinationReached)
                            agent.SetDestination(pointB.position);
                        else
                            agent.SetDestination(pointA.position);


                    }
                    
                }
                
            }
            
        }
        
    }
}
