import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import {useCallback} from "react";
import useLogout from "@/hooks/use-logout.js";

const useFetch = () => {
  const token = useSelector((state) => state[AUTH_SLICE].token)
  const doLogout = useLogout();
  return useCallback(async (url, options = {}) => {
    const returnObject = {
      success: false,
      data: undefined,
    }
    const fetchObject = {
      method: options?.method || 'GET',
      headers: new Headers(),
    }

    fetchObject.headers.append("Content-Type", "application/json")

    if (token) {
      fetchObject.headers.append("Authorization", `Bearer ${token}`)
    }


    if (['POST', 'PUT'].includes(fetchObject.method) && options?.values) {
      fetchObject.body = JSON.stringify(options?.values)
    }

    try {
      const response = await fetch(url, fetchObject);
      if (!response.ok) {
        if(response.status === 401 && token){
          doLogout();
        }
        throw new Error(`Response status: ${response.status}`);
      }
      const json = await response.json();

      returnObject.success = true;
      returnObject.data = json;

      return returnObject
    } catch (error) {
      console.log(error)
      console.error(error.message)
      return returnObject
    }
  }, [token]);

};


export default useFetch;
