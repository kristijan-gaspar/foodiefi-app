import css from "@features/layout/menu.module.css"
import buttonCss from "@components/button.module.css"
import clsx from "clsx";
import {NavLink, Route, Routes, useSearchParams} from "react-router";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import {
  Calendar,
  CirclePlus,
  Heart,
  LoaderCircle,
  SortDesc,
  Star,
  Tags,
  Weight,
  UserRoundCheck,
  ClipboardList
} from "lucide-react";
import {useEffect, useState} from "react";
import {URL_RECIPE_CATEGORIES} from "@utils/urls.js";
import useFetch from "@/hooks/use-fetch.js";

const getActiveClassName = ({isActive}) => clsx(isActive && css.active)

const POPOUTS = {
  categories: 'categories',
  calories: 'calories',
  sort: 'sort'
}

const Menu = () => {
  const doFetch = useFetch();
  const [, setSearch] = useSearchParams();

  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)

  const [categories, setCategories] = useState([]);
  const [isLoadingCategories, setIsLoadingCategories] = useState(false);

  const [openPopout, setOpenPopout] = useState('');

  useEffect(() => {
    let ignore = false;
    const fetchCategories = async () => {
      const response = await doFetch(URL_RECIPE_CATEGORIES);
      if (!ignore && response?.success && response?.data?.categories) {
        setCategories(response.data.categories)
      }
      setIsLoadingCategories(false)
    }
    setIsLoadingCategories(true);
    setCategories([])
    fetchCategories();

    return () => {
      ignore = true;
    }
  }, [doFetch]);

  return (
    <>
      <nav className={css.menu}>
        <Routes>
          <Route path="/" element={<>
            <button
              className={clsx(css.button, openPopout === POPOUTS.sort && css.active)}
              onClick={() => setOpenPopout((previousState) => previousState === POPOUTS.sort ? '' : POPOUTS.sort)}
            >
              <SortDesc width='1.5em' height="1.5em"/>
              Sort
            </button>
            <button
              className={clsx(css.button, openPopout === POPOUTS.categories && css.active)}
              onClick={() => setOpenPopout((previousState) => previousState === POPOUTS.categories ? '' : POPOUTS.categories)}
            >
              {isLoadingCategories ? <LoaderCircle className={buttonCss.loader}/> :
                <Tags width='1.5em' height="1.5em"/>}
              Category
            </button>
            <button
              className={clsx(css.button, openPopout === POPOUTS.calories && css.active)}
              onClick={() => setOpenPopout((previousState) => previousState === POPOUTS.calories ? '' : POPOUTS.calories)}
            >
              <Weight width='1.5em' height="1.5em"/>
              kCal
            </button>
          </>}/>
          <Route path="*"/>
        </Routes>
        {isLoggedIn && (
          <>
            <NavLink to="/" className={getActiveClassName}>
              <ClipboardList width='1.5em' height="1.5em"/>
              All
            </NavLink>
            <NavLink to="/recipe/new" className={getActiveClassName}>
              <CirclePlus width='1.5em' height="1.5em"/>
              Add
            </NavLink>
            <NavLink to="/recipes/liked" className={getActiveClassName}>
              <Heart width='1.5em' height="1.5em"/>
              Liked
            </NavLink>
            <NavLink to="/recipes/followed" className={getActiveClassName}>
              <UserRoundCheck width='1.5em' height="1.5em"/>
              Followed
            </NavLink>
          </>
        )}
      </nav>
      {openPopout === POPOUTS.sort && (
        <div className={clsx(css.options, css.menu, css.popout)}>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('sortBy') === 'like') {
                previous.delete('sortBy')
              } else {
                previous.set('sortBy', 'like')
              }
              return previous
            })}
          >
            <Heart width='1.5em' height="1.5em"/>
            Likes
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('sortBy') === 'rating') {
                previous.delete('sortBy')
              } else {
                previous.set('sortBy', 'rating')
              }
              return previous
            })}
          >
            <Star width='1.5em' height="1.5em"/>
            Ratings
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              previous.delete('sortBy')
              return previous
            })}
          >
            <Calendar width='1.5em' height="1.5em"/>
            Date
          </button>
        </div>
      )}
      {openPopout === POPOUTS.categories && !isLoadingCategories && (
        <div className={clsx(css.options, css.menu, css.popout)}>
          {categories.map((category) => (
            <button
              key={category.id}
              className={css.button}
              onClick={() => setSearch((previous) => {
                if (previous.get('category') === category.name) {
                  previous.delete('category')
                } else {
                  previous.set('category', category.name)
                }
                return previous
              })}
            >
              {category.name}
            </button>
          ))}
        </div>
      )}
      {openPopout === POPOUTS.calories && (
        <div className={clsx(css.options, css.menu, css.popout)}>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('max') === '50' && !previous.get('min')) {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.delete('min')
                previous.set('max', '50')
              }
              return previous
            })}
          >
            0-50 kCal
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('min') === '50' && previous.get('max') === '100') {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.set('min', '50')
                previous.set('max', '100')
              }
              return previous
            })}
          >
            50-100 kCal
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('min') === '100' && previous.get('max') === '250') {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.set('min', '100')
                previous.set('max', '250')
              }
              return previous
            })}
          >
            100-250 kCal
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('min') === '250' && previous.get('max') === '500') {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.set('min', '250')
                previous.set('max', '500')
              }
              return previous
            })}
          >
            250-500 kCal
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('min') === '500' && previous.get('max') === '1000') {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.set('min', '500')
                previous.set('max', '1000')
              }
              return previous
            })}
          >
            500-1000 kCal
          </button>
          <button
            className={css.button}
            onClick={() => setSearch((previous) => {
              if (previous.get('min') === '1000' && !previous.get('max')) {
                previous.delete('min')
                previous.delete('max')
              } else {
                previous.set('min', '1000')
                previous.delete('max')
              }
              return previous
            })}
          >
            1000+ kCal
          </button>
        </div>
      )}
    </>
  )
}

export default Menu
