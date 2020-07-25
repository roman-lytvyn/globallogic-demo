<template>
  <div>
    <v-data-table
      height="600px"
      :headers="headers"
      :items="brands"
      :options.sync="options"
      :loading="loading"
      sort-by="id"
      class="elevation-1"
    >
      <template v-slot:item.name="{ item }">
        <router-link :to="{ name: 'brandEdit', params: { id: item.id } }">{{
          item.name
        }}</router-link>
      </template>
      <template v-slot:item.actions="{ item }">
        <v-icon @click="deleteBrandAsync(item)">
          mdi-delete
        </v-icon>
      </template>
      <template v-slot:top>
        <v-toolbar flat>
          <v-toolbar-title>Brand list</v-toolbar-title>
          <v-divider class="mx-4" inset vertical></v-divider>
          <v-spacer></v-spacer>
          <v-btn color="primary" dark class="mb-2" @click="createBrand"
            >Create</v-btn
          >
        </v-toolbar>
      </template>
    </v-data-table>
  </div>
</template>
<script>
export default {
  name: "Home",
  data() {
    return {
      totalBrands: 0,
      brands: [],
      loading: true,
      options: {},
      headers: [
        {
          text: "Brand Id",
          align: "start",
          value: "id",
        },
        { text: "Brand Name", value: "name", width: "350px" },
        { text: "Sum of inventory by brand", value: "quantity" },
        { text: "Actions", value: "actions", sortable: false },
      ],
    };
  },
  watch: {
    options: {
      async handler() {
        await this.getBrandsFromServerAsync();
      },
      deep: true,
    },
  },
  async mounted() {
    await this.getBrandsFromServerAsync();
  },
  methods: {
    async getBrandsFromServerAsync() {
      this.loading = true;

      const { sortBy, sortDesc, page, itemsPerPage } = this.options;

      let sort = "";
      if (sortBy && sortBy[0]) sort += sortBy[0];
      if (sort && sortDesc && sortDesc[0]) sort += " desc";
      
      let brandList = await this.$api.Brand.GetBrandsAsync(
        sort,
        page,
        itemsPerPage
      );

      this.brands = brandList.items;
      this.totalBrands = brandList.totalCount;

      this.loading = false;
    },
    async deleteBrandAsync(item) {
      if (confirm("Are you sure you want to delete this item?")) {
        await this.$api.Brand.DeleteBrandAsync(item.id);
        await this.getBrandsFromServerAsync();
      }
    },
    createBrand() {
      this.$router.push({ name: "brandCreate" });
    },
  },
};
</script>

<style scoped></style>
