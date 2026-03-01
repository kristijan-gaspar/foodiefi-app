import Register from '@features/auth/register.jsx';
import Login from "@features/auth/login.jsx";
import UserLoader from "@features/auth/user-loader.jsx";
import Layout from "@features/layout/layout.jsx";
import {Navigate, Route, Routes} from "react-router";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import FourZeroFour from "@components/four-zero-four.jsx";
import RecipeUpdate from "@features/recipe/recipe-update.jsx";
import Recipes from "@features/recipe/recipes.jsx";
import Recipe from "@features/recipe/recipe.jsx";
import User from "@features/user/user.jsx";
import UserUpdate from "@features/user/user-update.jsx";
import Privacy from "@pages/privacy.jsx";
import TermsAndConditions from "@pages/terms-and-conditons.jsx";
import Disclaimer from "@pages/disclaimer.jsx";

function App() {
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)

  return (
    <>
      <UserLoader/>
        <Layout>
          <Routes>
            <Route path="/" element={<Recipes/>} />
            <Route path="/recipes/:type" element={<Recipes/>} />
            <Route path="/privacy" element={<Privacy/>} />
            <Route path="/disclaimer" element={<Disclaimer/>} />
            <Route path="/terms" element={<TermsAndConditions/>} />
            <Route path="login" element={isLoggedIn ? <Navigate to="/"/> : <Login />} />
            <Route path="register" element={isLoggedIn ? <Navigate to="/"/> : <Register />} />
            {isLoggedIn && (
              <>
                <Route path="profile" element={<UserUpdate />} />
                <Route path="recipe/new" element={<RecipeUpdate />} />
                <Route path="recipe/:id/edit" element={<RecipeUpdate />} />
              </>
            )}
            <Route path="recipe/:id" element={<Recipe />} />
            <Route path="user/:id" element={<User />} />
            <Route path="*" element={<FourZeroFour/>} />
          </Routes>
        </Layout>
    </>
  )
}

export default App
