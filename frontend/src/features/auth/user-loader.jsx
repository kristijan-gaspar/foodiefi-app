import {useSelector, useDispatch} from 'react-redux'
import {setToken, setUser} from '@features/auth/slice'
import {URL_USER, URL_USER_FOLLOWING} from "@utils/urls.js";
import useFetch from "@/hooks/use-fetch.js";
import {AUTH_SLICE} from "@utils/slices.js";
import {useEffect, useState} from "react";
import useLogout from "@/hooks/use-logout.js";

export const LS_KEY_TOKEN = 'user.token'

const UserLoader = () => {
  const dispatch = useDispatch()
  const token = useSelector((state) => state[AUTH_SLICE].token)
  const [activeToken, setActiveToken] = useState(() => token)
  const doFetch = useFetch();
  const doLogout = useLogout();
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)

  useEffect(() => {
    if (!token) {
      const lsToken = localStorage.getItem(LS_KEY_TOKEN);
      if (lsToken) {
        dispatch(setToken(lsToken))
      }
      return
    }

    if (token === activeToken) {
      return;
    }

    const getUser = async () => {
      setActiveToken(token);
      const responseUser = await doFetch(
        URL_USER,
      )
      const responseFollowers = await doFetch(
        URL_USER_FOLLOWING,
      )
      if (responseUser.success || responseFollowers.success) {
        dispatch(setUser({...responseUser.data, following: responseFollowers.data.following.map((user) => user.id)}))
      } else {
        doLogout();
      }
    }

    getUser();
  }, [activeToken, dispatch, doFetch, doLogout, isLoggedIn, token]);
}

export default UserLoader
