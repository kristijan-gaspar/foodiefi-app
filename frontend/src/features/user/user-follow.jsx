import useFetch from "@/hooks/use-fetch.js";
import css from "@features/user/user-follow.module.css"
import {useState} from "react";
import {UserRoundCheck} from "lucide-react";
import clsx from "clsx";
import Button from "@components/button.jsx";
import {useDispatch, useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import {URL_USER_FOLLOWING} from "@utils/urls.js";
import {setFollowing} from "@features/auth/slice.js";

const UserFollow = ({id: propertyId, className, onClick}) => {
  const doFetch = useFetch();
  const dispatch = useDispatch()
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)
  const following = useSelector((state) => state[AUTH_SLICE].user.following)
  const isFollowing = !!following.includes(propertyId);
  const [isLoadingLiked, setIsLoadingLiked] = useState(false);

  const toggleLike = async (event) => {
    event.preventDefault();
    event.stopPropagation();
    if (isLoadingLiked) {
      return false;
    }
    setIsLoadingLiked(true)
    const response = await doFetch(
      isFollowing ? `/api/user/unfollow/${propertyId}` : `/api/user/follow/${propertyId}`,
      {method: 'POST'}
    );
    if (response?.success && response?.data?.success) {
      const responseFollowers = await doFetch(
        URL_USER_FOLLOWING,
      )

      if (responseFollowers.success) {
        dispatch(setFollowing(responseFollowers.data.following.map((user) => user.id)))
      }
    }
    setIsLoadingLiked(false)
    if (typeof onClick === "function") {
      onClick()
    }
  }

  if (!isLoggedIn) {
    return;
  }

  return (
    <Button loading={isLoadingLiked} className={clsx(css.like, isFollowing && css.liked, className)}
            onClick={toggleLike}>
      <UserRoundCheck/>
    </Button>
  )
}

export default UserFollow
