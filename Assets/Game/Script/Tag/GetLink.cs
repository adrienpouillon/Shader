using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GetLink : MonoBehaviour
{
    [Serializable]
    public class Linker
    {
        public string _name;
        public GameObject _gameObject;

        public void SetAll(string name, GameObject gameObject)
        {
            _name = name;
            _gameObject = gameObject;
        }
    }

    [SerializeField] public List<Linker> _linkList;

    public Linker GetLinker(string name)
    {
        Linker link = _linkList.FirstOrDefault(i => i._name == name);
        if (link == null)
        {
            Debug.LogWarning("Impossible de trouver '" + name + "' vérifer son existance dans GetLink ou vérifer la string '" + name + "'");
            return null;
        }
        return link;
    }



}

